$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if(!(Test-Path -LiteralPath $csc)){throw '.NET Framework x64 compiler not found.'}
$out=Join-Path $PSScriptRoot 'build'
New-Item -ItemType Directory -Path $out -Force | Out-Null
$app=Join-Path $out 'WallpaperMask.exe'
$setup=Join-Path $out 'WallpaperMask-Setup.exe'
$generated=Join-Path $out 'WallpaperMaskSetup.generated.cs'
$icon=Join-Path $PSScriptRoot 'WallpaperMask.ico'
$manifest=Join-Path $PSScriptRoot 'setup.manifest'
& $csc /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/win32icon:$icon" "/out:$app" (Join-Path $PSScriptRoot 'WallpaperMask.cs') (Join-Path $PSScriptRoot 'Localization.cs')
if($LASTEXITCODE -ne 0){throw 'Application compilation failed.'}
$source=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'WallpaperMaskSetup.cs'))
$source=$source.Replace('9d0a0f0e1cc138d0a2a2da22db6b9092543fee1e6e5f64cc81323f66e731dd9a',(Get-FileHash $app).Hash.ToLowerInvariant())
$source=$source.Replace('d03e5e9b5825f9ab36aef2801fb65818812bd2d6e649ca71d6646e3fff01981e',(Get-FileHash $icon).Hash.ToLowerInvariant())
[IO.File]::WriteAllText($generated,$source,[Text.Encoding]::UTF8)
& $csc /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/win32icon:$icon" "/win32manifest:$manifest" "/resource:$app,WallpaperMask.exe" "/resource:$icon,WallpaperMask.ico" "/out:$setup" $generated (Join-Path $PSScriptRoot 'Localization.cs')
if($LASTEXITCODE -ne 0){throw 'Setup compilation failed.'}
Get-FileHash $setup
