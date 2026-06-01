FROM mcr.microsoft.com/dotnet/sdk:9.0 AS test
WORKDIR /src

# Copiar archivos de proyecto
COPY ["Firmeza.Tests/Firmeza.Tests.csproj", "Firmeza.Tests/"]
COPY ["Firmeza.API/Firmeza.API.csproj", "Firmeza.API/"]

# Copiar todo el código fuente
COPY . .

# Restore + build en un solo paso (evita errores NETSDK1064 con analyzers)
RUN dotnet build "Firmeza.Tests/Firmeza.Tests.csproj" -c Release

# Ejecutar pruebas — si fallan, el contenedor termina con código != 0
ENTRYPOINT ["dotnet", "test", "Firmeza.Tests/Firmeza.Tests.csproj", \
            "--no-build", "-c", "Release", \
            "--logger", "console;verbosity=normal"]
