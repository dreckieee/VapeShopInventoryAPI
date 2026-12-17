# check.ps1 - run from the repo root before every push.
# Stops at the first failing step.

$solution = 'VapeShopInventoryAPI.slnx'

Write-Host '1/3 Build (any warning fails)' -ForegroundColor Cyan
dotnet build $solution --no-incremental -warnaserror
if ($LASTEXITCODE -ne 0) { Write-Host 'FAILED: build' -ForegroundColor Red; exit 1 }

Write-Host '2/3 Whitespace format check' -ForegroundColor Cyan
dotnet format whitespace $solution --verify-no-changes
if ($LASTEXITCODE -ne 0) { Write-Host 'FAILED: format (run without --verify-no-changes to fix)' -ForegroundColor Red; exit 1 }

Write-Host '3/3 Tests' -ForegroundColor Cyan
dotnet test $solution --no-build
if ($LASTEXITCODE -ne 0) { Write-Host 'FAILED: tests' -ForegroundColor Red; exit 1 }

Write-Host 'All checks passed' -ForegroundColor Green
