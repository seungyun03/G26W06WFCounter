$ErrorActionPreference='Stop'
$out=Join-Path $PSScriptRoot 'TestResults'
$null=New-Item -ItemType Directory -Force $out
foreach($project in (Get-ChildItem $PSScriptRoot -Recurse -Filter *.csproj)) {
 & dotnet build $project.FullName -c Release --nologo -v quiet
 if($LASTEXITCODE -ne 0){throw 'Build failed'}
 $exe=Join-Path $project.DirectoryName "bin/Release/net10.0-windows/$($project.BaseName).exe"
 $report=Join-Path $out "$($project.Directory.Name).json"
 $p=Start-Process $exe -ArgumentList @('--self-test','--report',('"'+$report+'"')) -WindowStyle Hidden -Wait -PassThru
 if($p.ExitCode -ne 0){throw 'Self test failed'}
 $data=Get-Content $report -Raw | ConvertFrom-Json
 if(-not $data.success){throw 'Report failed'}
 Write-Output "$($project.Directory.Name): $($data.passed.Count) passed"
}
