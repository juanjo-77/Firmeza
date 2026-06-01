FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["Firmeza.Web/Firmeza.Web.csproj", "Firmeza.Web/"]
COPY Firmeza.Web/ Firmeza.Web/

# Restore + publish en un solo paso
RUN dotnet publish "Firmeza.Web/Firmeza.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Firmeza.Web.dll"]
