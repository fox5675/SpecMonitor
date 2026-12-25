@echo off
chcp 65001 >nul
title Spec Monitor Server - Installer bauen
echo.
echo  ===================================================
echo   Spec Monitor Server Official 0.1 - Installer bauen
echo   Entwickler: Fox, mit Unterstuetzung von KI (Claude)
echo  ===================================================
echo.
cd /d "%~dp0"

echo [1/2] Programm wird gebaut (inkl. .NET) ...
if exist "..\publish" rmdir /s /q "..\publish"
dotnet publish "..\server\SpecMonitor.Server\SpecMonitor.Server.csproj" -c Release -r win-x64 --self-contained true -o "..\publish"
if errorlevel 1 goto fehler

echo.
echo [2/2] Installer wird erstellt ...
set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" goto keininno
if not exist "License_en.txt" goto keinelizenz
if not exist "Lizenz_de.txt" goto keinelizenz
if not exist "Lizenzen.txt" goto keinelizenz
"%ISCC%" "SpecMonitorServer.iss"
if errorlevel 1 goto fehler

echo.
echo  FERTIG! Der Installer liegt im Ordner:
echo  %~dp0..\Setup
echo.
explorer "%~dp0..\Setup"
pause
exit /b 0

:keininno
echo.
echo  FEHLER: Inno Setup 6 wurde nicht gefunden.
echo  Bitte von https://jrsoftware.org/isdl.php installieren und nochmal starten.
pause
exit /b 1

:keinelizenz
echo.
echo  FEHLER: Die Lizenzdateien fehlen im Ordner installer
echo  (License_en.txt, Lizenz_de.txt, Lizenzen.txt).
pause
exit /b 1

:fehler
echo.
echo  FEHLER beim Bauen - bitte einen Screenshot von diesem Fenster an Claude schicken.
pause
exit /b 1
