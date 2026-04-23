param(
  [Parameter(Mandatory=$true)][string]$Destination
)

Write-Host "Copying template to $Destination"
Copy-Item -Path (Join-Path $PSScriptRoot 'vertical-slice-template') -Destination $Destination -Recurse -Force

Write-Host "Template copied. Update namespaces as needed."
