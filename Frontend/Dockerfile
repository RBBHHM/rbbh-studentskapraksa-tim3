FROM artifacts.rbi.tech/mcr.microsoft.com-docker-proxy/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /source
COPY NuGet.config ./
COPY Frontend/ Frontend/
RUN dotnet restore "Frontend/RBBH.CollateralAppraisal.Web.csproj" --configfile NuGet.config
RUN dotnet publish "Frontend/RBBH.CollateralAppraisal.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

FROM artifacts.rbi.tech/mcr.microsoft.com-docker-proxy/dotnet/aspnet:10.0
USER $APP_UID
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "DATA_CORE.dll"]
