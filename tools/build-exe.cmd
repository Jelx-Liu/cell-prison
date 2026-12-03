@echo off
setlocal
chcp 65001 >nul
cd /d "%~dp0"

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo [ERROR] csc.exe not found. .NET Framework 4 is required.
  exit /b 1
)

if not exist "..\index.html" (
  echo [ERROR] ..\index.html not found.
  exit /b 1
)

copy /y "..\index.html" "game.html" >nul

"%CSC%" /nologo /target:winexe /out:CellPrison15.exe /resource:game.html,game.html CellPrisonLauncher.cs
if errorlevel 1 (
  echo [ERROR] compile failed.
  exit /b 1
)

echo.
echo Built: tools\CellPrison15.exe
echo Rename it to 死狱细胞.exe before shipping.
