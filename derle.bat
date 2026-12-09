@echo off
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo .NET 8 SDK bulunamadi. Kurulum: https://dotnet.microsoft.com/download/dotnet/8.0 & pause & exit /b 1)
echo Yazili Okuyucu derleniyor...
dotnet publish YaziliOkuyucu.Desktop.csproj -c Release -o dist || (echo Derleme basarisiz. & pause & exit /b 1)
echo.
echo Hazir: %~dp0dist\YaziliOkuyucu.exe
pause
