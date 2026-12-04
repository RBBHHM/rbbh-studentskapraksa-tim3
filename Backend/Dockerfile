FROM artifacts.rbi.tech/mcr.microsoft.com-docker-proxy/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM artifacts.rbi.tech/mcr.microsoft.com-docker-proxy/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY Backend/CollateralAppraisal.csproj Backend/
COPY Backend/Application/RBBH.CollateralAppraisal.Application.csproj Backend/Application/
COPY Backend/Domain/RBBH.CollateralAppraisal.Domain.csproj Backend/Domain/
COPY Backend/Infrastructure/RBBH.CollateralAppraisal.Infrastructure.csproj Backend/Infrastructure/
COPY NuGet.config ./
RUN dotnet restore "Backend/CollateralAppraisal.csproj" --configfile "NuGet.config"
COPY Backend/. Backend/
WORKDIR /src/Backend
RUN dotnet publish "CollateralAppraisal.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/storage
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "PropertyValuation.dll"]
