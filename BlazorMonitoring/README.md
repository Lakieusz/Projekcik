
# Monitoring Maszyn (.NET 8 + Blazor + PostgreSQL)

## Uruchomienie

1. Zainstaluj .NET 8 SDK i Docker.
2. Uruchom PostgreSQL:
   ```bash
   docker run --name maszyny-db -e POSTGRES_PASSWORD=yourpassword -p 5432:5432 -d postgres
   ```
3. Załaduj bazę danych:
   ```bash
   docker cp monitoring_maszyn.sql maszyny-db:/monitoring_maszyn.sql
   docker exec -i maszyny-db psql -U postgres -d postgres -f /monitoring_maszyn.sql
   ```
4. Zmień connection string w `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=postgres;Username=postgres;Password=yourpassword"
     }
   }
   ```
5. Uruchom aplikację:
   ```bash
   dotnet run
   ```
