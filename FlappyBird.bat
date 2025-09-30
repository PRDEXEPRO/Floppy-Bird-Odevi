@echo off
echo ========================================
echo           FLAPPY BIRD OYUNU
echo ========================================
echo.
echo Oyun baslatiliyor...
echo.
echo Eger oyun acilmazsa:
echo 1. Windows Defender'i kontrol edin
echo 2. Antivirus programini kontrol edin
echo 3. Dosya izinlerini kontrol edin
echo.
echo Oyunu kapatmak icin ESC tusuna basin.
echo.
pause

REM Self-contained exe dosyasini calistir
cd /d "%~dp0"

REM Önce ana klasördeki exe dosyasını dene
if exist "FlappyBird.exe" (
    "FlappyBird.exe"
) else (
    REM Eğer ana klasörde yoksa, publish klasöründeki dosyayı kopyala ve çalıştır
    if exist "bin\Release\net6.0-windows\win-x64\publish\FlappyBird.exe" (
        copy "bin\Release\net6.0-windows\win-x64\publish\FlappyBird.exe" "FlappyBird.exe"
        "FlappyBird.exe"
    ) else (
        echo HATA: FlappyBird.exe dosyasi bulunamadi!
        echo Lutfen oyunu once derleyin: dotnet publish -c Release -r win-x64 --self-contained true
        pause
        exit /b 1
    )
)

echo.
echo Oyun kapandi.
pause
