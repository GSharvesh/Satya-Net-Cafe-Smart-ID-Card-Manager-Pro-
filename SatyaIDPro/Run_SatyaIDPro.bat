@echo off
title SATYA ID PRO - Launcher
color 0A
echo.
echo  ==========================================
echo    SATYA ID PRO - Professional ID Manager
echo  ==========================================
echo.
echo  Starting application...
echo.

SET EXE="D:\Satya Net Cafe\Satya Net Cafe - Smart ID Card Manager Pro\SatyaIDPro\src\SatyaIDPro.UI\bin\Debug\net8.0-windows\win-x64\SatyaIDPro.UI.exe"

IF NOT EXIST %EXE% (
    echo  ERROR: Application not found!
    echo  Please build the project first.
    pause
    exit /b 1
)

start "" %EXE%
echo  Application launched successfully!
echo  Login with:  admin / admin123
echo.
timeout /t 3 >nul
exit
