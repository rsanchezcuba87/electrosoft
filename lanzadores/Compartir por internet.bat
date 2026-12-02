@echo off
title Electrosoft - compartir por internet
cd /d "%~dp0"

rem Busca cloudflared en el PATH o en su carpeta de instalacion (por si Windows aun no actualizo el PATH).
set "CLOUDFLARED=cloudflared"
where cloudflared >nul 2>nul
if errorlevel 1 if exist "%ProgramFiles(x86)%\cloudflared\cloudflared.exe" set "CLOUDFLARED=%ProgramFiles(x86)%\cloudflared\cloudflared.exe"
if errorlevel 1 if exist "%ProgramFiles%\cloudflared\cloudflared.exe" set "CLOUDFLARED=%ProgramFiles%\cloudflared\cloudflared.exe"
"%CLOUDFLARED%" --version >nul 2>nul
if errorlevel 1 (
    echo.
    echo  Falta el programa "cloudflared". Instalalo una sola vez con este comando
    echo  ^(en una ventana de PowerShell o en la terminal de VS Code^) y vuelve a abrir este archivo:
    echo.
    echo      winget install --id Cloudflare.cloudflared
    echo.
    pause
    exit /b
)

echo.
echo  ==========================================================================
echo   Electrosoft se va a publicar en INTERNET con una direccion temporal.
echo   Cualquiera que tenga la direccion vera la pantalla de inicio de sesion.
echo.
echo   - Comparte la direccion solo con quien quieras que pruebe.
echo   - Dale un usuario TECNICO de prueba, nunca tu usuario de dueno.
echo   - Al terminar, cierra las DOS ventanas negras: la direccion deja de funcionar.
echo  ==========================================================================
echo.

rem 1) La web, solo en esta PC (el tunel se conecta a ella desde aqui mismo), en otra ventana.
start "Electrosoft (web)" /min cmd /c "cd /d "%~dp0..\src\TallerLaptops.Web" && set ASPNETCORE_ENVIRONMENT=Development&& dotnet run --no-launch-profile --urls http://localhost:5199"

echo  Arrancando la web... (unos segundos)
timeout /t 12 /nobreak >nul

echo.
echo  Ahora se abre el tunel. Busca abajo un recuadro con una direccion como:
echo.
echo      https://palabras-al-azar.trycloudflare.com
echo.
echo  Esa es la direccion que tienes que enviar (por WhatsApp, por ejemplo).
echo.
"%CLOUDFLARED%" tunnel --no-autoupdate --url http://localhost:5199
pause
