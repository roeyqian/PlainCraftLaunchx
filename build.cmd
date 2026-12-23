@echo off
setlocal
set "PCLX_MS_CLIENT_ID=ee31a90c-92c2-48eb-9700-c534aab49dba"
set "PCLX_WRITE_SECRET=1"
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\build-release.ps1"
set "buildExitCode=%ERRORLEVEL%"
if /I not "%~1"=="--no-pause" pause
exit /b %buildExitCode%
