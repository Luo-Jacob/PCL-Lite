param(
    [string]$CoreExePath = ''
)
$ErrorActionPreference = 'Stop'
$base = Split-Path -Parent $MyInvocation.MyCommand.Path
$outDir = Join-Path $base 'Compressed'
New-Item -ItemType Directory -Path $outDir -Force | Out-Null
if ([string]::IsNullOrEmpty($CoreExePath)) { $CoreExePath = Join-Path $base '..\Plain Craft Launcher 2\bin\PCL.Core.exe' }

$sources = @(
    @{ Name = 'PCL.Core.exe'; Path = $CoreExePath },
    @{ Name = 'PCLCS.dll'; Path = Join-Path $base '..\PCLCS\bin\PCLCS.dll' },
    @{ Name = 'MeloongCore.dll'; Path = Join-Path $base '..\PCLCS\bin\MeloongCore.dll' },
    @{ Name = 'MeloongCore.Wpf.dll'; Path = Join-Path $base '..\PCLCS\bin\MeloongCore.Wpf.dll' },
    @{ Name = 'Microsoft.Win32.Registry.dll'; Path = Join-Path $base '..\PCLCS\bin\Microsoft.Win32.Registry.dll' },
    @{ Name = 'Newtonsoft.Json.dll'; Path = Join-Path $base '..\Plain Craft Launcher 2\Resources\Newtonsoft.Json.dll' },
    @{ Name = 'Ookii.Dialogs.Wpf.dll'; Path = Join-Path $base '..\Plain Craft Launcher 2\Resources\Ookii.Dialogs.Wpf.dll' },
    @{ Name = 'ThrottleDebounce.dll'; Path = Join-Path $base '..\Plain Craft Launcher 2\Resources\ThrottleDebounce.dll' }
)

$rawTotal = 0; $gzTotal = 0
foreach ($s in $sources) {
    $srcPath = (Resolve-Path $s.Path).Path
    $dstPath = Join-Path $outDir ($s.Name + '.gz')
    $rawBytes = [System.IO.File]::ReadAllBytes($srcPath)
    $ms = New-Object System.IO.MemoryStream
    $gz = New-Object System.IO.Compression.GZipStream($ms, [System.IO.Compression.CompressionLevel]::Optimal)
    $gz.Write($rawBytes, 0, $rawBytes.Length)
    $gz.Close()
    $gzBytes = $ms.ToArray()
    [System.IO.File]::WriteAllBytes($dstPath, $gzBytes)
    $rawTotal += $rawBytes.Length
    $gzTotal += $gzBytes.Length
    Write-Output ("Compressed {0,-32} {1,9:N0} -> {2,9:N0}" -f $s.Name, $rawBytes.Length, $gzBytes.Length)
}
Write-Output ("TOTAL PAYLOAD: {0:N0} ({1:N2} MB) -> {2:N0} ({3:N2} MB)" -f $rawTotal, ($rawTotal/1MB), $gzTotal, ($gzTotal/1MB))
