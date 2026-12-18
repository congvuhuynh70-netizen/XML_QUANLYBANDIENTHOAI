@echo off
chcp 65001 >nul
title PhoneXML Store - Website Quan Ly & Ban Dien Thoai Di Dong (XML & AI)
echo ============================================================================
echo   WEBSITE QUAN LY VA BAN DIEN THOAI DI DONG TRUC TUYEN (XML + AI)
echo   Sinh vien: Pham Huu Nguyen (23115053122327) - Huynh Cong Vu (2415053122151)
echo ============================================================================
echo.
cd /d "%~dp0"
if exist "bin\Release\net8.0\QLBanDienThoaiWeb.exe" (
    echo [1/2] Dang mo trinh duyet tai http://localhost:5188 ...
    start "" "http://localhost:5188"
    echo [2/2] Dang khoi chay may chu ASP.NET Core 8.0 (Nhan Ctrl+C de dung)...
    "bin\Release\net8.0\QLBanDienThoaiWeb.exe" --urls "http://localhost:5188"
) else (
    echo [1/2] Dang mo trinh duyet tai http://localhost:5188 ...
    start "" "http://localhost:5188"
    echo [2/2] Dang bien dich va khoi chay bang dotnet run (Nhan Ctrl+C de dung)...
    dotnet run -c Release --urls "http://localhost:5188"
)
pause
