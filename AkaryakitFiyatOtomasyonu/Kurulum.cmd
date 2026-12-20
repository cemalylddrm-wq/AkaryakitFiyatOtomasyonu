@echo off
setlocal
chcp 65001 >nul
cd /d "%~dp0"

where sqlcmd >nul 2>&1
if errorlevel 1 (
    echo sqlcmd bulunamadi. SQL Server komut satiri araclarini kurun.
    pause
    exit /b 1
)

echo =====================================================
echo  AkaryakitFiyatDB kurulumu basliyor...
echo  Mevcut AkaryakitOtomasyonu veritabanina dokunulmaz.
echo =====================================================
echo.

sqlcmd -S "." -E -C -I -f 65001 -b -i "Database\00_RunAll.sql"
if errorlevel 1 (
    echo.
    echo Kurulum basarisiz oldu. Yukaridaki hata mesajini kontrol edin.
    pause
    exit /b 1
)

echo.
echo Kurulum tamamlandi.
echo Uygulama: bin\Debug\net48\AkaryakitFiyatOtomasyonu.exe
pause
