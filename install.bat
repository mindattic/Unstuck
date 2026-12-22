@echo off
rem Installs (or updates) Unstuck into the Release folder (R:\Apps\Unstuck): run.ps1's Redeploy. This does
rem NOT fix anything by itself - it builds the tray app, Unstuck.Electron.exe with the WPF UnstuckTaskbar.exe beside it
rem (needs the .NET 10 SDK and Node.js), and puts unstuck.ps1, unstuck.bat, logo.ico and commands\ beside them. To
rem actually unstick the desktop, run unstuck.bat (or press the tray hotkey). run.bat opens the full menu (Run, Redeploy).
title Install Unstuck
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0run.ps1" -Redeploy %*
set "RC=%ERRORLEVEL%"
if not "%RC%"=="0" echo. & echo Install finished with errors (exit code %RC%).
if "%~1"=="" pause
exit /b %RC%
