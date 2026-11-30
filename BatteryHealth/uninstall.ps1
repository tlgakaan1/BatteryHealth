$InstallDir = "$env:LOCALAPPDATA\BatteryHealth"
$shortcutPath = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs\BatteryHealth.lnk'

try {
    Get-Process -Name 'BatteryHealth.Overlay' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction Stop
    if (Test-Path -LiteralPath $shortcutPath) {
        Remove-Item -LiteralPath $shortcutPath -Force -ErrorAction Stop
        Write-Host 'Başlat menüsü kısayolu silindi.' -ForegroundColor Green
    }
    $userPath = [Environment]::GetEnvironmentVariable('PATH', 'User')
    $entries = @($userPath -split ';' | Where-Object {
        -not [string]::Equals($_, $InstallDir, [StringComparison]::OrdinalIgnoreCase)
    })
    $newPath = $entries -join ';'
    if ($newPath -ne $userPath) {
        [Environment]::SetEnvironmentVariable('PATH', $newPath, 'User')
        Write-Host 'BatteryHealth kullanıcı PATH yolundan çıkarıldı.' -ForegroundColor Green
    }
    if (Test-Path -LiteralPath $InstallDir) {
        Remove-Item -LiteralPath $InstallDir -Recurse -Force -ErrorAction Stop
        Write-Host 'BatteryHealth dosyaları silindi.' -ForegroundColor Green
    }
    Write-Host 'Kaldırma tamamlandı. PATH değişikliği yeni terminallerde geçerlidir.' -ForegroundColor Green
    Write-Host '.NET Desktop Runtime başka uygulamalarca kullanılabileceği için kaldırılmadı.' -ForegroundColor Yellow
}
catch {
    Write-Host "Kaldırma başarısız: $($_.Exception.Message)" -ForegroundColor Red
}
