FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY IdentityAPI/IdentityAPI.csproj IdentityAPI/
RUN dotnet restore IdentityAPI/IdentityAPI.csproj

COPY IdentityAPI/ IdentityAPI/
RUN dotnet publish IdentityAPI/IdentityAPI.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "IdentityAPI.dll"]