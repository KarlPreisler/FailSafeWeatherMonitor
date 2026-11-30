# FailSafe WeatherMonitor

Konsolapplikation i C# (.NET 11) som samlar in väderdata till en SQL Server-databas med Entity Framework Core.
Inlämningsuppgift 2 i kursen Databashantering (KYH, DevSecOps).

## Funktioner
- **Importera historisk data från fil:** läser `weather_data.csv`, validerar varje rad, hoppar över dubbletter och sparar resten. Förkastade rader skrivs till `bad_data.log`.
- **Hämta live-data från API:** hämtar aktuell temperatur och luftfuktighet för Göteborg från Open-Meteo och sparar mätningen.
- **Visa väderstatistik:** listar alla mätstationer, visar en vald stations mätningar sorterade efter tid samt högsta, lägsta och genomsnittlig temperatur.

## Köra programmet
1. Klona repot och öppna lösningsfilen `FailSafeWeatherMonitor/FailSafeWeatherMonitor.slnx` i Visual Studio.
2. Starta programmet (F5). Databasen `FailSafeWeatherMonitor` skapas automatiskt i `(localdb)\MSSQLLocalDB` via EF Core-migreringarna.

Anslutningssträngen ligger i `FailSafeWeatherMonitor/appsettings.json`.
`bad_data.log` skapas i programmets körmapp (`bin/Debug/net11.0`). Den fullständiga sökvägen visas efter importen.

## Projektstruktur
| Mapp / fil | Ansvar |
|---|---|
| `Models/` | Entiteten `WeatherDataPoint` och `TemperatureStatistics` |
| `Data/WeatherDbContext.cs` | Kopplingen till databasen och det unika indexet på station + tid |
| `Data/WeatherRepository.cs` | All databasåtkomst: spara med dubblettkontroll och hämta statistik |
| `Services/CsvWeatherImporter.cs` | Läser och validerar datafilen och skriver `bad_data.log` |
| `Services/OpenMeteoService.cs` | Anropar Open-Meteo |
| `Program.cs` | Menyn och presentationen med Spectre.Console |
| `Migrations/` | Databasschemat, genererat av EF Core |

## Validering av datafilen
En rad förkastas om den har fel antal fält, saknar stationsnamn, har ett ogiltigt datum, saknar eller har ett ogiltigt mätvärde, eller har ett orimligt värde (temperatur utanför −60 till 60 °C, luftfuktighet utanför 0–100 %).
Mätvärden med decimalkomma (t.ex. `9,8`) räddas genom att kommat byts mot punkt. Av filens 200 rader förkastas därför 9.

Dubbletter (samma station och tidpunkt) stoppas i två lager: koden kontrollerar mot databasen innan den sparar, och ett unikt index på `(StationName, Timestamp)` stoppar dem i databasen.
