# PokeRomWiki

## Configuración de PostgreSQL

La API usa PostgreSQL mediante Entity Framework Core y Npgsql. Configura la cadena de conexión `ConnectionStrings:DefaultConnection` antes de iniciar la API; no se guarda ninguna contraseña en los archivos del repositorio.

En PowerShell, puedes proporcionarla como variable de entorno para la sesión actual:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=pokeromwiki;Username=postgres;Password=<tu-contraseña>"
dotnet run --project .\PokeRomWiki.API\PokeRomWiki.API.csproj
```

Reemplaza `tu-contraseña` con la contraseña de tu usuario PostgreSQL. También puedes guardar la cadena localmente con User Secrets:

```powershell
dotnet user-secrets init --project .\PokeRomWiki.API\PokeRomWiki.API.csproj
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=pokeromwiki;Username=postgres;Password=<tu-contraseña>" --project .\PokeRomWiki.API\PokeRomWiki.API.csproj
```
