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
echo  AkaryakitFiyatDB - mevcut veritabanini guncelle
echo  - 04_StoredProcedures.sql : SP'ler CREATE OR ALTER ile yenilenir
echo  - 07_SehirleriEkle.sql   : 81 il + ek istasyonlar + eksik fiyatlar eklenir
echo  - 08_FiyatAraliklari.sql : mevcut fiyatlar guncel bantlara cekilir
echo.
echo  Mevcut istasyonlar, guncelleme tarihleri ve FiyatLog kayitlari korunur.
echo  Islem idempotenttir; birden fazla calistirilabilir.
echo  Once yedek almaniz onerilir.
echo =====================================================
echo.

echo [1/3] Stored Procedure'ler guncelleniyor...
sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\04_StoredProcedures.sql"
if errorlevel 1 (
    echo.
    echo SP guncellemesi basarisiz oldu. Yukaridaki hata mesajini kontrol edin.
    pause
    exit /b 1
)

echo.
echo [2/3] 81 il ve ek istasyonlar ekleniyor...
sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\07_SehirleriEkle.sql"
if errorlevel 1 (
    echo.
    echo Ekleme basarisiz oldu. Yukaridaki hata mesajini kontrol edin.
    pause
    exit /b 1
)

echo.
echo [3/3] Fiyat bantlari guncelleniyor...
sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\08_FiyatAraliklari.sql"
if errorlevel 1 (
    echo.
    echo Fiyat guncellemesi basarisiz oldu. Yukaridaki hata mesajini kontrol edin.
    pause
    exit /b 1
)

echo.
echo Guncelleme tamamlandi.
pause
