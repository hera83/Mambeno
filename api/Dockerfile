# api/Dockerfile - bygges med løsningens rod som context (docker compose build)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore separat, så pakke-laget kun bygges om, når csproj ændres.
COPY api/api.csproj api/
RUN dotnet restore api/api.csproj
COPY . .
RUN dotnet publish api/api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# app_dbs/ og app_files/ gives til app-brugeren, før der skiftes væk fra root, så nye volumes arver ejerskabet.
RUN mkdir -p /app/app_dbs /app/app_files && chown -R $APP_UID /app/app_dbs /app/app_files
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=5000
ENV TZ=Europe/Copenhagen
EXPOSE 5000
ENTRYPOINT ["dotnet", "api.dll"]
