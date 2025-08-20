$configDir = ".\Data\Mappings"
$files = Get-ChildItem -Path $configDir -Filter "*Configuration.cs"

foreach ($file in $files) {
    $content = Get-Content -Path $file.FullName -Raw
    if ($content -match "builder\.HasKey\(.*\);") {
        Write-Host "Removing HasKey from $($file.Name)"
        $content = $content -replace ".*builder\.HasKey\(.*\);.*`n", ""
        Set-Content -Path $file.FullName -Value $content
    }
}

Write-Host "Configuration files updated."

