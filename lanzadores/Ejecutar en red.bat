@echo off
title Electrosoft (red local)
cd /d "%~dp0..\src\TallerLaptops.Web"
echo.
echo  Electrosoft abierto a la red local (WiFi) y a Tailscale si esta instalado.
echo  En el movil abre en el navegador una de estas direcciones (la 100.x es la de Tailscale):
echo.
for /f "usebackq delims=" %%i in (`powershell -NoProfile -Command "Get-NetIPAddress -AddressFamily IPv4 | Where-Object { $_.InterfaceAlias -match 'Wi-Fi|Ethernet|Tailscale' -and $_.InterfaceAlias -notmatch 'VMware|vEthernet' -and $_.IPAddress -notlike '169.254.*' } | ForEach-Object { $_.IPAddress }"`) do echo      http://%%i:5199
echo.
echo  Cierra esta ventana para dejar de compartirlo.
echo.
rem Modo Development para que lea la contrasena de PostgreSQL guardada con "dotnet user-secrets".
set ASPNETCORE_ENVIRONMENT=Development
dotnet run --no-launch-profile --urls http://0.0.0.0:5199
pause
