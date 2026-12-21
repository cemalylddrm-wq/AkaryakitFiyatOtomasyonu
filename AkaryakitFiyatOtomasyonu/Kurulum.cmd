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
echo  AkaryakitFiyatDB TAM kurulum basliyor...
echo  DIKKAT: AkaryakitFiyatDB silinip sifirdan olusturulur.
echo  (81 il, 93 istasyon, 558 fiyat, 6 yakit, SP'ler, trigger)
echo  Mevcut AkaryakitOtomasyonu veritabanina dokunulmaz.
echo.
echo  Mevcut AkaryakitFiyatDB verinizi korumak istiyorsaniz
echo  bu dosyayi degil, IlleriEkle.cmd dosyasini kullanin.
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
