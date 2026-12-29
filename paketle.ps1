# Surum paketini hazirlar: cikti\<mod>-<surum>.zip. Icinde kurulum programi ve elle kurulum icin scripts klasoru vardir.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$kok = $PSScriptRoot
$mod = [IO.File]::ReadAllText("$kok\mod.json") | ConvertFrom-Json
$ad = [IO.Path]::GetFileNameWithoutExtension($mod.ana)
& powershell -NoProfile -ExecutionPolicy Bypass -File "$kok\kurulum\derle.ps1"
if ($LASTEXITCODE -ne 0) { throw 'Kurulum programi derlenemedi' }
$zip = "$kok\cikti\$ad-$($mod.surum).zip"
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip }
$arsiv = [IO.Compression.ZipFile]::Open($zip, 'Create')
try {
  $dosyalar = [ordered]@{ "$ad-Setup.exe" = "$kok\cikti\$ad-Setup.exe"; 'Barlow-OFL.txt' = "$kok\kurulum\yazi\OFL.txt" }
  foreach ($d in @(Get-Item -LiteralPath "$kok\$($mod.ana)") + @(Get-ChildItem -LiteralPath "$kok\scripts\$ad" -Recurse -File)) { $dosyalar[$d.FullName.Substring($kok.Length + 1).Replace('\', '/')] = $d.FullName }
  foreach ($g in $dosyalar.Keys) { [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($arsiv, $dosyalar[$g], $g, 'Optimal') }
}
finally { $arsiv.Dispose() }
(Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLower() + '  ' + (Split-Path -Leaf $zip)
