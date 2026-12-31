@echo off
cd /d "%~dp0"

set "NODEPLOY=-p:EnableModDeploy=false -p:EnableModZip=false"

dotnet clean -c Release %NODEPLOY% || goto :error
dotnet restore || goto :error
dotnet test -c Release --no-restore %NODEPLOY% || goto :error
dotnet build -c Release --no-restore || goto :error

echo Mod deployed!
pause
exit /b 0

:error
echo Error! Mod not deployed.
pause
exit /b 1