[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$Repo = 'tlgakaan1/BatteryHealth'
$InstallDir = "$env:LOCALAPPDATA\BatteryHealth"
$SourceDir = $env:BATTERYHEALTH_SOURCE
$TempDir = Join-Path ([IO.Path]::GetTempPath()) ([IO.Path]::GetRandomFileName())

function Get-Asset {
    param([string]$Name, [string]$Destination)
    if ($SourceDir) {
        Copy-Item -LiteralPath (Join-Path $SourceDir $Name) -Destination $Destination -ErrorAction Stop
    }
    else {
        Invoke-WebRequest -Uri "https://github.com/$Repo/releases/latest/download/$Name" -OutFile $Destination -UserAgent 'Mozilla/5.0' -ErrorAction Stop
    }
}

function Test-Hash {
    param([string]$Directory, [string]$Name, [string[]]$Checksums)
    $pattern = '^[a-fA-F0-9]{64}  ' + [regex]::Escape($Name) + '$'
    $entries = @($Checksums | Where-Object { $_ -match $pattern })
    if ($entries.Count -ne 1) { return $false }
    $actual = (Get-FileHash -LiteralPath (Join-Path $Directory $Name) -Algorithm SHA256 -ErrorAction Stop).Hash
    return [string]::Equals($entries[0].Substring(0, 64), $actual, [StringComparison]::OrdinalIgnoreCase)
}

function Install-Runtime {
    if (Test-Path -Path "$env:ProgramFiles\dotnet\shared\Microsoft.WindowsDesktop.App\10.*") {
        Write-Host '.NET 10 Desktop Runtime yüklü.' -ForegroundColor Green
        return
    }
    if (Get-Command winget -ErrorAction SilentlyContinue) {
        Write-Host '.NET 10 Desktop Runtime kuruluyor; yönetici onayı istenebilir.' -ForegroundColor Cyan
        try {
            & winget install --id Microsoft.DotNet.DesktopRuntime.10 -e --silent --accept-package-agreements --accept-source-agreements
            if ($LASTEXITCODE -eq 0) { return }
        }
        catch {
            Write-Host "Runtime kurulumu başarısız: $($_.Exception.Message)" -ForegroundColor Yellow
        }
    }
    Write-Host '.NET 10 Desktop Runtime kurulamadı veya winget bulunamadı.' -ForegroundColor Yellow
    Write-Host 'Elle kurulum: https://dotnet.microsoft.com/download/dotnet/10.0' -ForegroundColor Yellow
    Write-Host 'Komut satırı aracı yine çalışır.' -ForegroundColor Yellow
}

function New-Shortcut {
    $shortcutPath = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs\BatteryHealth.lnk'
    $shell = New-Object -ComObject WScript.Shell
    $shortcut = $shell.CreateShortcut($shortcutPath)
    $shortcut.TargetPath = Join-Path $InstallDir 'BatteryHealth.Overlay.exe'
    $shortcut.WorkingDirectory = $InstallDir
    $shortcut.Hotkey = 'CTRL+ALT+B'
    $shortcut.Description = 'Pil sağlığı kartı (Ctrl+Alt+B)'
    $shortcut.Save()
}

try {
    New-Item -ItemType Directory -Path $TempDir -ErrorAction Stop | Out-Null
    Write-Host 'BatteryHealth dosyaları hazırlanıyor...' -ForegroundColor Cyan
    foreach ($name in @('SHA256SUMS.txt', 'BatteryHealth.exe', 'BatteryHealth.Overlay.exe')) {
        Get-Asset -Name $name -Destination (Join-Path $TempDir $name)
    }
    $checksums = @(Get-Content -LiteralPath (Join-Path $TempDir 'SHA256SUMS.txt') -ErrorAction Stop)
    foreach ($name in @('BatteryHealth.exe', 'BatteryHealth.Overlay.exe')) {
        if (-not (Test-Hash -Directory $TempDir -Name $name -Checksums $checksums)) {
            Write-Host "SHA256 doğrulaması başarısız: $name. Kurulum yapılmadı." -ForegroundColor Red
            return
        }
    }
    Write-Host 'SHA256 doğrulaması başarılı.' -ForegroundColor Green
    Get-Process -Name 'BatteryHealth.Overlay' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction Stop
    if (Get-Process -Name 'BatteryHealth' -ErrorAction SilentlyContinue) {
        Write-Host 'BatteryHealth bir terminalde açık. Lütfen kapatıp kurulumu tekrar çalıştırın.' -ForegroundColor Yellow
        return
    }
    New-Item -ItemType Directory -Path $InstallDir -Force -ErrorAction Stop | Out-Null
    foreach ($name in @('BatteryHealth.exe', 'BatteryHealth.Overlay.exe')) {
        Copy-Item -LiteralPath (Join-Path $TempDir $name) -Destination (Join-Path $InstallDir $name) -Force -ErrorAction Stop
    }
    $userPath = [Environment]::GetEnvironmentVariable('PATH', 'User')
    if (@($userPath -split ';' | Where-Object { $_ -eq $InstallDir }).Count -eq 0) {
        $newPath = if ([string]::IsNullOrEmpty($userPath)) { $InstallDir } else { "$userPath;$InstallDir" }
        [Environment]::SetEnvironmentVariable('PATH', $newPath, 'User')
        Write-Host 'Kullanıcı PATH yolu güncellendi.' -ForegroundColor Green
    }
    Install-Runtime
    New-Shortcut
    Write-Host "Kurulum tamamlandı: $InstallDir\BatteryHealth.exe ve BatteryHealth.Overlay.exe" -ForegroundColor Green
    Write-Host 'Yeni terminalde batteryhealth komutunu kullanabilirsiniz.' -ForegroundColor Green
    Write-Host 'Kart için Ctrl+Alt+B tuşlarına basın; çalışmazsa bir kez oturumu kapatıp açın.' -ForegroundColor Cyan
    Write-Host 'Kaldırma: irm https://raw.githubusercontent.com/tlgakaan1/BatteryHealth/master/BatteryHealth/uninstall.ps1 | iex' -ForegroundColor Cyan
}
catch {
    Write-Host "Kurulum başarısız: $($_.Exception.Message)" -ForegroundColor Red
}
finally {
    if (Test-Path -LiteralPath $TempDir) {
        Remove-Item -LiteralPath $TempDir -Recurse -Force -ErrorAction SilentlyContinue
    }
}
