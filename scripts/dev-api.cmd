@echo off
setlocal
cd /d "%~dp0.."
set "ASPNETCORE_ENVIRONMENT=Development"
set "DOTNET_ENVIRONMENT=Development"
dotnet run --project "src\Api\RBBH.CollateralAppraisal.Api.csproj" --no-launch-profile --urls http://127.0.0.1:5002
