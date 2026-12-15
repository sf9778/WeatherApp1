# WeatherApp

[Uporabniška navodila](docs/Uporabniska-navodila.md)

## Start the app and PostgreSQL

Use Docker Desktop with Linux containers. Start Docker Desktop. Open PowerShell in the repository root.
You can use the terminal in Visual Studio or VS Code.

```bash
if (!(Test-Path .env)) {
    Set-Content .env ("POSTGRES_PASSWORD=" + [guid]::NewGuid().ToString("N")) -Encoding ascii
}
docker compose up -d --build --wait
```

Open [WeatherApp](http://127.0.0.1:8080). Register a local test account. Use a password that you use only for this app.

Compose waits for PostgreSQL and supplies the connection to the app.
If you reuse the database volume, keep the same password in `.env`.
Keep `.env` private. Use this HTTP setup only for local development.

Use `docker compose logs app` to check startup errors.
Use `docker compose down` to stop both services and keep the data.

## Local administrator

In Development, sign in with username `Admin` and password `Admin`.
Open [Admin](http://127.0.0.1:8080/admin) to see the daily totals and the most requested areas.
Only the `Administrator` role has access. The account total includes the local administrator.
The daily registration count excludes the seed account.

Keep the development app on localhost. Never use these credentials or the development database for deployment.

## Run the app from an IDE

Install the .NET 10 SDK. Create `.env` as shown above.
Run these commands in the same terminal.

```bash
docker compose up -d --wait db
$password = (Get-Content .env | Where-Object { $_ -like 'POSTGRES_PASSWORD=*' }) -replace '^POSTGRES_PASSWORD=', ''
$env:ConnectionStrings__Weather = "Host=127.0.0.1;Port=5433;Database=weather;Username=weather;Password=$password"
dotnet run --launch-profile http
```

Open the URL from the terminal.

## Database schema

- ASP.NET Core Identity stores accounts in `AspNetUsers` and related tables.
- `Favorites` has an integer key. Each account can save a coordinate pair once. Account deletion removes its favorites.
- `Usage` stores daily UTC totals. `Requests` counts usable forecasts. `AirQualityRequests` counts results with a European Air Quality Index.
- `ActiveUsers` counts each account once per UTC day across both result types. The next request clears prior days from `daily_visitors`.
- `daily_visitors` stores a daily hash of each active account ID. Keep these hashes private.
- `Registrations` and `FavoritesAdded` count new records. Renames and duplicate saves do not increase these totals.
- `Areas` groups both result types by coordinates rounded to one decimal place. The totals measure requests, not distinct visitors.

Use this query to find the most requested areas for the current UTC day.

```sql
SELECT "Latitude", "Longitude", "Requests"
FROM "Areas"
WHERE "Day" = (now() AT TIME ZONE 'UTC')::date
ORDER BY "Requests" DESC, "Latitude", "Longitude"
LIMIT 10;
```

`ApplicationDbContext` defines the schema. The app applies EF Core migrations from `Data/Migrations` at startup.
If your database predates the first migration, copy its data into a fresh migrated database before use.

## Run the tests

```bash
docker compose --profile test run --rm --build tests
```

The tests use a temporary database with a unique name. The database role needs permission to create databases.
For a local test run, use the IDE setup above and run these commands.

```bash
$env:ConnectionStrings__WeatherTests = $env:ConnectionStrings__Weather
dotnet test Tests/WeatherApp.Tests.csproj
```
