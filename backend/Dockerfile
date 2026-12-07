# syntax=docker/dockerfile:1

# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first (cached unless the project files change)
COPY ServiceDesk.sln ./
COPY ServiceDesk.Api/ServiceDesk.Api.csproj ServiceDesk.Api/
RUN dotnet restore ServiceDesk.Api/ServiceDesk.Api.csproj

COPY . .
RUN dotnet publish ServiceDesk.Api/ServiceDesk.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
USER app
ENTRYPOINT ["dotnet", "ServiceDesk.Api.dll"]
