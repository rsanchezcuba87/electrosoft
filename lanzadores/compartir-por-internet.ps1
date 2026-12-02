# Electrosoft: publica la web en internet con un túnel rápido de Cloudflare (dirección https temporal).
# Lo abre "Compartir por internet.bat". Todo corre en esta ventana: al cerrarla se cierran la web y el túnel.
param(
    # Solo para comprobar que funciona: obtiene la dirección, la prueba y termina.
    [switch]$SoloComprobar
)

$ErrorActionPreference = 'Stop'
$Host.UI.RawUI.WindowTitle = 'Electrosoft - compartir por internet'

$raiz      = Split-Path -Parent $PSScriptRoot
$proyecto  = Join-Path $raiz 'src\TallerLaptops.Web'
$puerto    = 5199
$urlLocal  = "http://localhost:$puerto"
$metricas  = 'localhost:20241'          # panel interno de cloudflared, de ahí se lee la dirección pública
$carpetaLog = Join-Path $env:TEMP 'electrosoft-compartir'
New-Item -ItemType Directory -Force $carpetaLog | Out-Null

function Linea($texto = '', $color = 'Gray') { Write-Host $texto -ForegroundColor $color }

function Salir($mensaje) {
    Linea
    Linea $mensaje 'Red'
    Linea
    if (-not $SoloComprobar) { Read-Host 'Pulsa Enter para cerrar' | Out-Null }
    exit 1
}

function WebResponde {
    try { (Invoke-WebRequest "$urlLocal/Cuenta/Login" -UseBasicParsing -TimeoutSec 5).StatusCode -eq 200 } catch { $false }
}

function DireccionDelTunel {
    try { $r = Invoke-RestMethod "http://$metricas/quicktunnel" -TimeoutSec 3; if ($r.hostname) { "https://$($r.hostname)" } } catch { $null }
}

# ---------- 1) cloudflared ----------
$cloudflared = (Get-Command cloudflared -ErrorAction SilentlyContinue).Source
if (-not $cloudflared) {
    foreach ($c in "${env:ProgramFiles(x86)}\cloudflared\cloudflared.exe", "$env:ProgramFiles\cloudflared\cloudflared.exe") {
        if (Test-Path $c) { $cloudflared = $c; break }
    }
}
if (-not $cloudflared) {
    Salir ("Falta el programa cloudflared. Instálalo una sola vez con este comando y vuelve a abrir este archivo:`n`n" +
           "    winget install --id Cloudflare.cloudflared")
}

# Cierra túneles de Electrosoft que hayan quedado abiertos de otra vez.
Get-CimInstance Win32_Process -Filter "Name='cloudflared.exe'" |
    Where-Object { $_.CommandLine -match [regex]::Escape($urlLocal) } |
    ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }

Linea
Linea ' ==========================================================================' 'Yellow'
Linea '  Electrosoft se va a publicar en INTERNET con una dirección temporal.' 'Yellow'
Linea '  - Comparte la dirección solo con quien quieras que pruebe.' 'Yellow'
Linea '  - Dale un usuario TÉCNICO de prueba, nunca tu usuario de dueño.' 'Yellow'
Linea '  - Para terminar, CIERRA ESTA VENTANA: la dirección deja de funcionar.' 'Yellow'
Linea ' ==========================================================================' 'Yellow'
Linea

# ---------- 2) La web ----------
$web = $null
if (WebResponde) {
    Linea ' La web ya estaba abierta en este equipo: se usa esa.' 'Green'
} else {
    Linea ' Arrancando la web (la primera vez puede tardar un minuto)...'
    $env:ASPNETCORE_ENVIRONMENT = 'Development'   # para que lea la contraseña de PostgreSQL (user-secrets)
    $web = Start-Process -FilePath 'dotnet' -WorkingDirectory $proyecto -NoNewWindow -PassThru `
        -ArgumentList "run --no-launch-profile --urls $urlLocal" `
        -RedirectStandardOutput (Join-Path $carpetaLog 'web.log') -RedirectStandardError (Join-Path $carpetaLog 'web-errores.log')

    $limite = (Get-Date).AddSeconds(180)
    while (-not (WebResponde)) {
        if ($web.HasExited) {
            Salir (" La web no pudo arrancar. Causas habituales:`n" +
                   "  - PostgreSQL está apagado (búscalo en Servicios de Windows: postgresql-x64-19).`n" +
                   "  - La web ya está abierta con F5 en VS Code: ciérrala (Shift+F5) y vuelve a intentarlo.`n" +
                   "  Detalle del error: $carpetaLog\web.log")
        }
        if ((Get-Date) -gt $limite) { Salir ' La web tarda demasiado en arrancar. Ciérralo todo y vuelve a intentarlo.' }
        Start-Sleep -Seconds 2
    }
    Linea ' La web está lista.' 'Green'
}

# ---------- 3) El túnel (con reintentos) ----------
# --protocol http2: va por TCP (puerto 443), funciona aunque la red bloquee QUIC/UDP.
function AbrirTunel([int]$intento) {
    $log = Join-Path $carpetaLog "tunel-$intento.log"
    Start-Process -FilePath $cloudflared -NoNewWindow -PassThru `
        -ArgumentList "tunnel --no-autoupdate --protocol http2 --metrics $metricas --url $urlLocal" `
        -RedirectStandardOutput (Join-Path $carpetaLog "tunel-$intento-salida.log") -RedirectStandardError $log
}

$direccion = $null
$tunel = $null
for ($intento = 1; $intento -le 5 -and -not $direccion; $intento++) {
    Linea " Abriendo el túnel de internet (intento $intento de 5)..."
    $tunel = AbrirTunel $intento
    $limite = (Get-Date).AddSeconds(45)
    while (-not $direccion -and -not $tunel.HasExited -and (Get-Date) -lt $limite) {
        Start-Sleep -Seconds 2
        $direccion = DireccionDelTunel
    }
    if (-not $direccion) {
        if (-not $tunel.HasExited) { Stop-Process -Id $tunel.Id -Force -ErrorAction SilentlyContinue }
        Linea '  No respondió, se reintenta en unos segundos...' 'DarkYellow'
        Start-Sleep -Seconds 5
    }
}
if (-not $direccion) {
    Salir (" No se pudo abrir el túnel después de 5 intentos. Comprueba que tienes internet y vuelve a intentarlo.`n" +
           "  Detalle: $carpetaLog")
}

# Espera a que la dirección responda desde internet (Cloudflare tarda unos segundos en activarla).
Linea ' Túnel abierto. Comprobando que la dirección ya responde desde internet...'
$responde = $false
$limite = (Get-Date).AddSeconds(90)
while (-not $responde -and (Get-Date) -lt $limite) {
    try { $responde = (Invoke-WebRequest "$direccion/Cuenta/Login" -UseBasicParsing -TimeoutSec 10).StatusCode -eq 200 } catch { Start-Sleep -Seconds 3 }
}

try { Set-Clipboard -Value $direccion; $copiada = $true } catch { $copiada = $false }

Linea
Linea ' ##########################################################################' 'Cyan'
Linea '   DIRECCIÓN PARA COMPARTIR:' 'Cyan'
Linea
Linea "     $direccion" 'White'
Linea
if ($copiada) { Linea '   (ya está copiada: pégala en WhatsApp con Ctrl+V)' 'Cyan' }
if ($responde) { Linea '   Comprobado: responde desde internet.' 'Green' }
else { Linea '   Puede tardar un minuto más en abrir; si da error en el móvil, espera y recarga.' 'DarkYellow' }
Linea ' ##########################################################################' 'Cyan'
Linea
Linea ' Mientras esta ventana siga abierta, la dirección funciona. Para terminar, ciérrala.'
Linea

if ($SoloComprobar) {
    "RESULTADO: $direccion | responde=$responde"
    Stop-Process -Id $tunel.Id -Force -ErrorAction SilentlyContinue
    if ($web) { Get-CimInstance Win32_Process | Where-Object { $_.CommandLine -match "--urls $([regex]::Escape($urlLocal))" } |
        ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue } }
    exit 0
}

# ---------- 4) Vigilancia: si el túnel se cae, se vuelve a abrir solo ----------
while ($true) {
    Start-Sleep -Seconds 5
    if ($tunel.HasExited) {
        Linea ' El túnel se cayó. Abriendo uno nuevo (la dirección CAMBIA)...' 'DarkYellow'
        $intento++
        $tunel = AbrirTunel $intento
        $nueva = $null
        $limite = (Get-Date).AddSeconds(45)
        while (-not $nueva -and -not $tunel.HasExited -and (Get-Date) -lt $limite) { Start-Sleep -Seconds 2; $nueva = DireccionDelTunel }
        if ($nueva) {
            try { Set-Clipboard -Value $nueva } catch {}
            Linea
            Linea "   NUEVA DIRECCIÓN: $nueva   (copiada al portapapeles)" 'Cyan'
            Linea
        }
    }
    if ($web -and $web.HasExited) { Salir ' La web se cerró. Vuelve a abrir este archivo.' }
}
