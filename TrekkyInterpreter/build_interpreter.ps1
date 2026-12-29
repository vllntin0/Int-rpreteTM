$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$outExe = Join-Path $root "TrekkyInterpreter.exe"

Write-Host "Compilando TrekkyInterpreter.exe..."
& $csc /nologo /target:winexe /out:$outExe `
    /r:System.Windows.Forms.dll `
    /r:System.Drawing.dll `
    /r:System.Web.Extensions.dll `
    (Join-Path $root "InterpreterApp.cs")

if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

Write-Host "Listo: $outExe"
