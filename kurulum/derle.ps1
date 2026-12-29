# Kurulum programini Windows'un icindeki C# derleyicisiyle derler. -Deneme verilirse testleri derleyip calistirir.
# -Kip canli: gercek VISE paketini indirip sahte bir port klasorune kurar.
# Moda ozel her sey ust klasordeki mod.json ve scripts klasorundedir.
param([switch]$Deneme, [string]$Cikti, [string]$Resim, [string]$Kip)
$ErrorActionPreference = 'Stop'
$kok = $PSScriptRoot
$depo = Split-Path -Parent $kok
$net = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$mod = [IO.File]::ReadAllText("$depo\mod.json") | ConvertFrom-Json
$dosya = [IO.Path]::GetFileNameWithoutExtension($mod.ana)

# Surum iki yerde yazar; farkliysa kurulum yanlis bilgi verir.
$ilk = [IO.File]::ReadAllLines("$depo\$($mod.ana)")[0]
if ($ilk -notmatch '^--\D*(\d+\.\d+\.\d+)' -or $Matches[1] -ne $mod.surum) { throw "mod.json surumu $($mod.surum), betigin ilk satiri: $ilk" }

$gecici = Join-Path ([IO.Path]::GetTempPath()) ("joune-kurulum-" + [Guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Force $gecici | Out-Null
try {
  if (-not $Cikti) { $Cikti = if ($Deneme) { "$gecici\deneme.exe" } else { "$depo\cikti\$dosya-Setup.exe" } }
  New-Item -ItemType Directory -Force (Split-Path -Parent $Cikti) | Out-Null
  $ad = [IO.Path]::GetFileNameWithoutExtension($Cikti)

  # Yazi tipi WPF'nin kendi kaynak dosyasina (<program adi>.g.resources) konur; pack:// adresi onu orada arar.
  $yazi = New-Object Resources.ResourceWriter "$gecici\yazi.resources"
  $yazi.AddResource('yazi/barlowsemicondensed-bold.ttf', (New-Object IO.MemoryStream (, [IO.File]::ReadAllBytes("$kok\yazi\BarlowSemiCondensed-Bold.ttf"))))
  $yazi.Close()
  [IO.File]::WriteAllText("$gecici\Surum.cs", "using System.Reflection;`r`n[assembly: AssemblyTitle(`"$($mod.ad) Setup`")]`r`n[assembly: AssemblyProduct(`"$($mod.ad)`")]`r`n[assembly: AssemblyVersion(`"$($mod.surum).0`")]`r`n[assembly: AssemblyFileVersion(`"$($mod.surum).0`")]`r`n")

  $arg = @("/target:$(if ($Deneme) { 'exe' } else { 'winexe' })", '/optimize+', '/codepage:65001', '/warn:4', '/platform:x64', "/lib:`"$net`",`"$net\WPF`"", "/win32manifest:`"$kok\app.manifest`"",
    "/resource:`"$kok\Pencere.xaml`",Pencere.xaml", "/resource:`"$depo\mod.json`",mod.json", "/resource:`"$gecici\yazi.resources`",$ad.g.resources", "/out:`"$Cikti`"")
  $arg += 'PresentationFramework', 'PresentationCore', 'WindowsBase', 'System.Xaml', 'System.Web.Extensions', 'System.Net.Http', 'System.IO.Compression', 'System.IO.Compression.FileSystem', 'System.Numerics' |
    ForEach-Object { "/reference:$_.dll" }
  foreach ($d in @(Get-Item -LiteralPath "$depo\$($mod.ana)") + @(Get-ChildItem -LiteralPath "$depo\scripts\$dosya" -Recurse -File)) {
    $arg += "/resource:`"$($d.FullName)`",$($d.FullName.Substring($depo.Length + 1).Replace('\', '/'))"
  }
  $arg += @(Get-ChildItem "$kok\*.cs") + @(Get-Item "$gecici\Surum.cs") | ForEach-Object { "`"$($_.FullName)`"" }
  if ($Deneme) { $arg += "`"$kok\testler\Deneme.cs`"", '/main:Deneme' }
  [IO.File]::WriteAllLines("$gecici\derle.rsp", [string[]]$arg, (New-Object Text.UTF8Encoding $true))
  & "$net\csc.exe" /nologo "@$gecici\derle.rsp"
  $kod = $LASTEXITCODE
  if ($kod -eq 0 -and $Deneme) {
    if (-not $Resim) { $Resim = "$gecici\resim" }
    New-Item -ItemType Directory -Force $Resim | Out-Null
    if ($Kip) { & $Cikti $Resim $Kip } else { & $Cikti $Resim }
    $kod = $LASTEXITCODE
  }
}
finally { Remove-Item -LiteralPath $gecici -Recurse -Force -ErrorAction SilentlyContinue }
exit $kod
