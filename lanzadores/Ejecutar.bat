@echo off
title Electrosoft
cd /d "%~dp0..\src\TallerLaptops.Web"
echo Iniciando Electrosoft... (cierra esta ventana para detenerlo)
rem Modo Development para que lea la contrasena de PostgreSQL guardada con "dotnet user-secrets".
set ASPNETCORE_ENVIRONMENT=Development
start "" cmd /c "timeout /t 8 >nul & start http://localhost:5199"
dotnet run --no-launch-profile --urls http://localhost:5199
pause
