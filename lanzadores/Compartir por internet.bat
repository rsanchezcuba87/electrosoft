@echo off
title Electrosoft - compartir por internet
rem Publica Electrosoft en internet con un tunel de Cloudflare. Toda la logica esta en compartir-por-internet.ps1.
rem Para terminar basta con cerrar la ventana: se cierran la web y el tunel.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0compartir-por-internet.ps1"
