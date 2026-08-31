# SQL Server, SSMS i EF Core migracije

Jedini vanjski način konfiguracije baze je:

```text
Database__ServerName=SQL-SERVER-ILI-SERVER,1433
Database__Name=PropertyValuationDB
Database__IntegratedSecurity=false
Database__User=<OCP Secret>
Database__Password=<OCP Secret>
```

Za lokalni SSMS/Windows identitet koristite `localhost\SQLEXPRESS`, naziv
`PropertyValuationDB` i `Database__IntegratedSecurity=true`. Prazni
ServerName i Name u Developmentu biraju seedovanu InMemory bazu. Djelimična
konfiguracija je greška, a Production bez SQL konfiguracije ne starta.

U Developmentu se konfigurisana veza kratko provjerava pri startupu. Ako SQL
Server nije dostupan zbog mreže/VPN-a, aplikacija ispisuje warning i koristi
seedovanu InMemory bazu. Production nikada ne prelazi na InMemory.

Nakon izmjene EF modela generišite i commitujte migraciju:

```powershell
$env:Database__ServerName='localhost\SQLEXPRESS'
$env:Database__Name='PropertyValuationDB'
$env:Database__IntegratedSecurity='true'
dotnet ef migrations add NazivPromjene `
  --project PropertyValuation/Infrastructure/RBBH.CollateralAppraisal.Infrastructure.csproj `
  --startup-project PropertyValuation/PropertyValuation.csproj `
  --output-dir Persistence/Migrations `
  --context ApplicationDbContext
```

Backend pri startupu primjenjuje sve neprimijenjene migracije. Referentni
šifrarnici i definicije rola pune se idempotentno; demo vještaci i narudžbe
samo u Development/Staging okruženju. Produkcija se ne puni demo podacima.
Enkripcija veze je uvijek uključena, a prije produkcijske migracije obavezni su
pregled generisanog SQL-a i backup.
