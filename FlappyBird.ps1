# Flappy Bird Oyunu Çalıştırma Script'i
Write-Host "🎮 Flappy Bird Oyunu Başlatılıyor..." -ForegroundColor Green
Write-Host ""
Write-Host "Eğer .NET SDK yüklü değilse, oyun açılmayacaktır." -ForegroundColor Yellow
Write-Host ".NET SDK indirmek için: https://dotnet.microsoft.com/download" -ForegroundColor Cyan
Write-Host ""
Write-Host "Devam etmek için herhangi bir tuşa basın..." -ForegroundColor White
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

try {
    Write-Host "Oyun başlatılıyor..." -ForegroundColor Green
    dotnet run
}
catch {
    Write-Host "❌ Hata: .NET SDK bulunamadı!" -ForegroundColor Red
    Write-Host "Lütfen .NET 6.0 SDK'yı indirin: https://dotnet.microsoft.com/download" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Çıkmak için herhangi bir tuşa basın..." -ForegroundColor White
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

