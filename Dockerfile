# Stage 1: Build-miljø med .NET 9 SDK (udelades fra det færdige runtime-image for mindre angrebsflade)
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Kopiér projektfilen først og kør restore, så Docker kan cache NuGet-pakker som eget lag
COPY IdentityAPI/IdentityAPI.csproj IdentityAPI/
RUN dotnet restore IdentityAPI/IdentityAPI.csproj

# Kopiér resten af kildekoden og publicér i Release-mode
COPY IdentityAPI/ IdentityAPI/
RUN dotnet publish IdentityAPI/IdentityAPI.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Slankt runtime-image kun med ASP.NET Core runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# Lyt internt på port 8080 og kør som uprivilegeret non-root-bruger (princippet om mindste privilegium)
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "IdentityAPI.dll"]