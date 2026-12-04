$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path $csc)) { throw 'csc.exe not found (.NET Framework 4.x required).' }

$dist = Join-Path $root 'dist'
if (-not (Test-Path $dist)) { New-Item -ItemType Directory -Path $dist | Out-Null }

$out = Join-Path $dist 'Windows-Multi-Tool-GUI.exe'
$sources = Get-ChildItem -LiteralPath $root -Filter *.cs | ForEach-Object { $_.FullName }

$args = @(
    '/nologo', '/target:winexe', '/platform:anycpu', '/optimize+',
    ('/out:"' + $out + '"'),
    ('/win32manifest:"' + (Join-Path $root 'app.manifest') + '"'),
    ('/win32icon:"' + (Join-Path $root 'app.ico') + '"'),
    '/reference:System.dll', '/reference:System.Core.dll',
    '/reference:System.Drawing.dll', '/reference:System.Windows.Forms.dll',
    '/reference:System.Management.dll'
) + $sources

& $csc @args
if ($LASTEXITCODE -ne 0) { throw ("Build failed with exit code " + $LASTEXITCODE) }

Write-Host ("Built: " + $out)
