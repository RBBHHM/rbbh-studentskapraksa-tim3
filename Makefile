.PHONY: restore build test run-api run-web

restore:
	dotnet restore PropertyValuation/PropertyValuation.slnx --configfile PropertyValuation/nuget.config

build:
	dotnet build PropertyValuation/PropertyValuation.slnx -c Release --no-restore

test:
	dotnet test PropertyValuation/PropertyValuation.slnx --no-restore

run-api:
	dotnet run --project PropertyValuation/PropertyValuation.csproj

run-web:
	dotnet run --project Frontend/RBBH.CollateralAppraisal.Web.csproj
