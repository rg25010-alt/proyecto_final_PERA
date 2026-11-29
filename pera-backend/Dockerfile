FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY pera-backend/Pera.Backend.csproj pera-backend/
RUN dotnet restore pera-backend/Pera.Backend.csproj

COPY pera-backend/ pera-backend/
RUN dotnet publish pera-backend/Pera.Backend.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Pera.Backend.dll"]
