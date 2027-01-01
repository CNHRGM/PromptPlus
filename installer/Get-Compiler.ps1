# Build dependency, never shipped to end users.
[CmdletBinding()]
param([uri]$Proxy)
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot '..\test-builds\inno-6.7.4'
New-Item -ItemType Directory -Path $root -Force | Out-Null
$package = Join-Path $root 'innosetup-6.7.4.exe'
$src = 'https://github.com/jrsoftware/issrc/releases/download/is-6_7_4/innosetup-6.7.4.exe'
$sha = 'a549929319f9120716677c685535ca4671e4b937b5fdc87e2585f32d8eb30e8c'
$options = @{}
if ($Proxy) { $options.Proxy = $Proxy }
if (!(Test-Path -LiteralPath $package)) {
    Invoke-WebRequest -Uri $src -OutFile $package -TimeoutSec 120 @options
}
if ((Get-FileHash -LiteralPath $package -Algorithm SHA256).Hash -ne $sha) {
    throw 'Inno Setup package checksum mismatch'
}
$dest = Join-Path $root 'compiler'
$argsList = '/PORTABLE=1 /CURRENTUSER /VERYSILENT /NORESTART /SUPPRESSMSGBOXES /DIR="' + $dest + '"'
$proc = Start-Process -FilePath $package -ArgumentList $argsList -Wait -PassThru -WindowStyle Hidden
if ($proc.ExitCode -ne 0) { throw "Inno Setup extraction failed ($($proc.ExitCode))" }
(Get-Item -LiteralPath (Join-Path $dest 'ISCC.exe')).FullName
