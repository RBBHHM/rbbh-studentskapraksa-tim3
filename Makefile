.PHONY: restore build test run-api run-web

restore:
	dotnet restore CollateralAppraisal.slnx --configfile NuGet.config

build:
	dotnet build CollateralAppraisal.slnx -c Release --no-restore

test:
	dotnet test CollateralAppraisal.slnx --no-restore

run-api:
	dotnet run --project Backend/CollateralAppraisal.csproj

run-web:
	dotnet run --project Frontend/RBBH.CollateralAppraisal.Web.csproj
