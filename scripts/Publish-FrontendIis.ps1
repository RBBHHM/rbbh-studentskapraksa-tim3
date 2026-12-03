[CmdletBinding()]
param(
    [string] $OutputDirectory = (Join-Path $PSScriptRoot '..\artifacts\iis')
)

$ErrorActionPreference = 'Stop'
$repo = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$project = Join-Path $repo 'Frontend\RBBH.CollateralAppraisal.Web.csproj'
$nugetConfig = Join-Path $repo 'PropertyValuation\nuget.config'
$output = [System.IO.Path]::GetFullPath($OutputDirectory)
$stage = Join-Path $output "publish-$([Guid]::NewGuid().ToString('N'))"
$zip = Join-Path $output 'rbbh-collateral-appraisal-front.zip'

New-Item -ItemType Directory -Path $output -Force | Out-Null
try {
    & dotnet publish $project --configuration Release --configfile $nugetConfig --output $stage
    if ($LASTEXITCODE -ne 0) { throw 'Blazor publish nije uspio.' }
    foreach ($file in @('web.config', 'DATA_CORE.dll')) {
        if (-not (Test-Path -LiteralPath (Join-Path $stage $file))) {
            throw "Blazor paket nema $file."
        }
    }
    Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip -CompressionLevel Optimal -Force
}
finally {
    if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
}

Write-Host "IIS paket je spreman: $zip"
