$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /win32icon:duck.ico /out:FengPet.exe Duck.cs Pet.cs Tests.cs
if ($LASTEXITCODE) {throw "Compilation failed"}
$process = Start-Process .\FengPet.exe -ArgumentList '--test' -WindowStyle Hidden -Wait -PassThru
if ($process.ExitCode) {throw "Test failed $($process.ExitCode)"}
Write-Host 'Build and tests passed'
