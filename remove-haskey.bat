@echo off
echo Removing HasKey from configuration files...

for /r ".\Data\Mappings" %%f in (*Configuration.cs) do (
    echo Processing %%f
    powershell -Command "(Get-Content '%%f') -replace '.*builder\.HasKey\(.*\);.*', '' | Set-Content '%%f'"
)

echo Done!
