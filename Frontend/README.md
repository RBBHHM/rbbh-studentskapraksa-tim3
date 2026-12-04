# Procjena kolaterala

Blazor Interactive Server koristi zajedničke RBI biblioteke iz Tim 1 repoa (revizija `6d0a976`). Frontend i ASP.NET Core API su odvojeni projekti u rješenju `CollateralAppraisal.slnx`. Blazor je frontend koji koriste Makefile i IIS skripta za pakiranje. Prethodni React kod u `src/Web` služi kao referenca za poređenje funkcionalnosti tokom UAT-a.

## Pokretanje

U Visual Studiju otvoriti rješenje i odabrati startup projekt `RBBH.CollateralAppraisal.Web` s profilom **Collateral Appraisal Blazor**. Za razvoj s pravom prijavom postaviti sljedeće vrijednosti kroz **Manage User Secrets**, odnosno za UAT kroz konfiguraciju i tajne na strani hosta.

| Postavka | Vrijednost |
| --- | --- |
| `Authentication:Authority` | HTTPS URL realm-a `rbbh` na odobrenom UAT Keycloaku |
| `Authentication:ClientId` | UAT confidential client, npr. `bc63e0fa` |
| `Authentication:ClientSecret` | Tajna tog klijenta |
| `Apis:BaseUrl` | Odobreni HTTPS 3scale URL za ovaj servis. Lokalno, uz pokrenut backend, može se koristiti `http://localhost:5002/` ako njegova JWT konfiguracija prihvata Keycloak token. |
| `ConnectionStrings:SessionCache` | Zajednički Redis dostupan aplikacijskim instancama u UAT/PROD |
| `DataProtection:KeyDirectory` | Zaštićen i trajan direktorij ključeva zajednički instancama u UAT/PROD |

Keycloak vraća authorization code na `/signin-oidc` na javnom HTTPS hostu Blazor aplikacije. Odjava koristi `/signout-callback-oidc`. Oba callbacka trebaju biti registrovana za taj host. Blazor server razmjenjuje code, sprema tokene u serversku sesiju i prosljeđuje access token prema API-ju kroz 3scale. Gateway treba proslijediti korisnički bearer token, a API provjerava realm i audience. Ako je gateway podešen da traži i posebnu aplikacijsku vjerodajnicu, potrebno je uskladiti odobreni način njenog prosljeđivanja s administratorom 3scale.

IIS treba hostati ASP.NET Core publish aplikaciju i omogućiti Blazor SignalR vezu na `/_blazor`. Kod balansiranja hostova SignalR zahtijeva afinitet sesije ili odgovarajuću infrastrukturu. Callback zahtjevi završavaju na Blazor hostu. Bez Keycloak konfiguracije razvojni host prikazuje poruku da prijava nije podešena.

## IIS paket

`scripts/Publish-FrontendIis.ps1` priprema ZIP s ASP.NET Core aplikacijom, `web.config` i `DATA_CORE.dll`. IIS host zahtijeva .NET 10 Hosting Bundle. Konfiguraciju okruženja postaviti izvan direktorija koji se zamjenjuje paketom. Prije prebacivanja aktivnog sajta pokrenuti paket na UAT sajtu uz stvarne postavke Keycloaka i 3scale.

## UAT provjera

- Prijava, povratak na `/signin-oidc`, odjava i promjena aktivne uloge.
- Pretraga i paginacija narudžbi, kreiranje i izmjena nacrta te izvršavanje radnji dostupnih u trenutnom statusu.
- Uvoz i preuzimanje dokumenata, ponude, mišljenja, fakture i završna procjena.
- Administracija korisnika, uloga i šifarnika te uvoz u dva koraka s pregledom i potvrdom.
- Izvještaji, protokol, revizijski trag i zdravstvene provjere servisa.

## Zajedničko pokretanje u Visual Studiju

Iz korijena otvorite `CollateralAppraisal.slnx`, postavite konfiguraciju **Debug** i izaberite **Collateral Appraisal (Windows Debug)**. Držite checkout direktno u `%USERPROFILE%\source\repos\<repo>` da oba projekta zadovolje odobrenu putanju.

| Projekt | Odobreni izvršni fajl | Lokalni URL |
| --- | --- | --- |
| Backend | `Backend\bin\Debug\net10.0\DATA_CORE.exe` | `http://localhost:5002` |
| Frontend | `Frontend\bin\Debug\net10.0\DATA_CORE.exe` | `https://localhost:7183` |

Backend profil pokreće odobreni fajl direktno. Backend apphost učitava `PropertyValuation.dll`, a frontend učitava svoj `DATA_CORE.dll`. Zajednički solution profil koristi jedan web `Project` profil, za frontend. Samostalni backend CLI i dalje koristi vlastite `http` i `https` profile.

## Dijagnostika UAT prijave

Na IIS-u otvorite `/health/live`, zatim `/app` i pregledajte prvi 302 odgovor. Domena u odredištu treba biti odobreni Keycloak, a `redirect_uri` javni HTTPS host aplikacije sa `/signin-oidc`. Ako povratak na `/signin-oidc` završi na `/error`, provjerite zapis `OIDC remote authentication failed` u logu Blazor hosta i odgovarajući događaj u Keycloaku. Provjerite confidential client, autorizacijski code flow, tačne redirect URI-je, pristup hosta prema Keycloaku i dostupnost spremišta sesije. Nakon uspješne prijave provjerite `GET /api/me` kroz 3scale. Status API-ja tada razlikuje problem gatewaya ili JWT audiencea od neuspjelog OIDC callbacka.


Kod greške 404 nakon prijave prvo provjerite `/api/me`. Frontend na konfiguriranu adresu servisa dodaje `api/…`. Ako je unesena adresa završavala s `/api`, frontend normalizira putanju da segment postoji samo jednom. Log `ApiResponseDiagnostics` prikazuje HTTP status, host i putanju bez query parametara ili tokena. Ako `/api/me` radi, a samo `/api/notifications/mine` vraća 404, provjerite mapiranje te rute na 3scale i verziju backenda iza gatewaya.

### Prefiks rute na 3scale

Zadana konfiguracija dodaje `api/` putanjama backenda. Ako administrator potvrdi da javna 3scale ruta koristi drugačiji prefiks, postavite `Apis:RoutePrefix` na taj prefiks. Prazna vrijednost odgovara ruti na kojoj gateway nudi `/me` i `/notifications/mine` direktno ispod `Apis:BaseUrl`. Kod eksplicitnog prefiksa `Apis:BaseUrl` se koristi kao korijen servisa, uz dopisanu završnu kosu crtu.

U razvojnom okruženju poruka za 404 prikazuje izračunato odredište profila. Log `ApiResponseDiagnostics` daje putanju konkretnog poziva.

### Lokalni backend na portu 5002

Profil **Collateral Appraisal (Windows Debug)** pokreće backend na `http://localhost:5002/` i Blazor na `https://localhost:7183/`. Frontend u Development okruženju podrazumijevano koristi lokalni API. Postavka `Apis:BaseUrl` u User Secrets i dalje ima prednost.

Zajednički Windows Debug profil koristi postojeću SQL Server bazu i Keycloak postavke iz lokalnog `.env`. Za SQL su potrebni `Database__ServerName` i `Database__Name`, uz integrisanu autentifikaciju ili odgovarajuće SQL vjerodajnice. Za JWT su potrebni `Keycloak__Enabled=true`, `Keycloak__Authority` i `Keycloak__Audience`. Root `.env` učitava se i pri startu iz direktorija `Backend`. Zajednički profil odbija start ako konfiguracija nedostaje, a SQL greška je vidljiva u backend logu.

`/health/live` provjerava proces. `/api/health/db` provjerava vezu s bazom. `/api/me` zahtijeva bearer token. Ako se nakon F5 pojavi poruka o audienceu, `Keycloak__Audience` mora odgovarati namjenskom API audienceu u `aud` claimu. Ako mapper nedostaje, Keycloak administrator treba dodati namjenski API audience access tokenu frontend klijenta. Nakon promjene konfiguracije prijavite se ponovo.

Lokalni Windows profil pri startu provjerava vezu s postojećom bazom. Migracije i seed se pokreću kroz odvojeno održavanje baze. Za privremenu razvojnu bazu dostupan je zaseban backend profil **Collateral Appraisal Backend (Temporary)**.
