param([switch]$Desktop,[switch]$Screens)
$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$fw="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
if(!(Test-Path "$fw\csc.exe")){$fw="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319"}
$dir=".build\run-$([Guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $dir,dist -Force | Out-Null
function Invoke-Compiler {
    & "$fw\csc.exe" /nologo /optimize+ /codepage:65001 /platform:anycpu @args
    if($LASTEXITCODE -ne 0){throw 'Compilation failed'}
}
function Invoke-Check {
    param([string]$Name)
    & ".build\$Name.exe" $dir
    if($LASTEXITCODE -ne 0){throw "$Name failed"}
}
$gui=@('/target:winexe','/win32manifest:src\app.manifest','/win32icon:brand\nightshift-icon.ico')
$wpf=@("/lib:$fw\WPF",'/r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,Microsoft.CSharp.dll')
Invoke-Compiler @gui @wpf /out:dist\NightShift.exe '/res:src\Main.xaml,Main.xaml' '/res:brand\nightshift-128.png,logo.png' '/res:brand\nightshift-icon.ico,icon.ico' src\App.cs src\Engine.cs src\Windows.cs src\Shortcut.cs
Invoke-Compiler @gui /out:dist\NightShift-Setup.exe '/r:System.Windows.Forms.dll,Microsoft.CSharp.dll' '/res:dist\NightShift.exe,NightShift.exe' installer\Setup.cs src\Shortcut.cs
Copy-Item dist\NightShift.exe .build\NightShift.exe
Invoke-Compiler /out:.build\EngineTest.exe '/r:.build\NightShift.exe' tests\EngineTest.cs
Invoke-Check EngineTest
Compress-Archive -LiteralPath dist\NightShift.exe,installer\Readme.txt,LICENSE -DestinationPath dist\NightShift-Portable.zip -Force
Invoke-Compiler /out:.build\PackageTest.exe '/r:System.Drawing.dll,System.IO.Compression.FileSystem.dll,Microsoft.CSharp.dll' tests\PackageTest.cs
Invoke-Check PackageTest
if($Desktop -or $Screens){
    Invoke-Compiler @wpf /out:.build\Desktop.exe '/r:.build\NightShift.exe' tests\Desktop.cs
    Invoke-Check Desktop
    if($Screens){Copy-Item "$dir\nightshift-*.png" site\assets}
}
Get-FileHash dist\NightShift.exe,dist\NightShift-Portable.zip,dist\NightShift-Setup.exe -Algorithm SHA256 |
  ForEach-Object { "$($_.Hash.ToLowerInvariant())  $(Split-Path $_.Path -Leaf)" } | Set-Content dist\SHA256SUMS.txt -Encoding ASCII
Get-Content dist\SHA256SUMS.txt
Write-Output "Isolated test files: $dir"
