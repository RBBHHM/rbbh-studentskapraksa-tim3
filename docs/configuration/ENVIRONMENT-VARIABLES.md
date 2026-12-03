# Konfiguracija okruženja

Lokalno kopirajte `.env.example` u `.env` u korijenu repozitorija. Fajl `.env`
je gitignored; učitavaju ga i API pri direktnom `dotnet run` i
`scripts/dev-api.cmd`. OCP environment varijable imaju prednost nad `.env`
vrijednostima. Stvarne lozinke ne upisujte u `appsettings.json`, dokumentaciju
ni primjer konfiguracije.

## Backend/OCP

| Varijabla | Obavezna | Svrha |
|---|---:|---|
| `ASPNETCORE_ENVIRONMENT` | da | `Development`, `Staging` ili `Production`. |
| `Database__ServerName` | produkcija | SQL Server/instance. |
| `Database__Name` | produkcija | Naziv baze, npr. `PropertyValuationDB`. |
| `Database__IntegratedSecurity` | ne | `true` za Windows identitet; na OCP obično `false`. |
| `Database__User` / `Database__Password` | SQL auth | OCP Secret. |
| `Keycloak__Enabled` | produkcija | Uključuje JWT bearer validaciju. |
| `Keycloak__Authority` | uz Keycloak | Realm URL; iz njega se izvode admin base URL i realm. |
| `Keycloak__Audience` | uz Keycloak | Očekivani API audience. |
| `KeycloakAdmin__ClientId` / `ClientSecret` | admin funkcije | Least-privilege service account za role/korisnike. |

## Frontend/IIS

Blazor host koristi serverske postavke `Authentication:Authority`, `Authentication:ClientId`, `Authentication:ClientSecret` i `Apis:BaseUrl`. Lokalno ih postavite kroz **Manage User Secrets** na frontend projektu. Za IIS i UAT pogledajte [upute za frontend](../../Frontend/README.md).
