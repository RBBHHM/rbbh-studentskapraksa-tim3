# Procjena kolaterala

Blazor Interactive Server koristi zajedničke RBI biblioteke iz Tim 1 repoa (revizija `6d0a976`). Frontend i ASP.NET Core API su odvojeni projekti u rješenju `PropertyValuation/PropertyValuation.slnx`. Blazor je frontend koji koriste Makefile i IIS skripta za pakiranje. Prethodni React kod u `src/Web` služi kao referenca za poređenje funkcionalnosti tokom UAT-a.

## Pokretanje

U Visual Studiju otvoriti rješenje i odabrati startup projekt `RBBH.CollateralAppraisal.Web` s profilom **Collateral Appraisal Blazor**. Za razvoj s pravom prijavom postaviti sljedeće vrijednosti kroz **Manage User Secrets**, odnosno za UAT kroz konfiguraciju i tajne na strani hosta.

| Postavka | Vrijednost |
| --- | --- |
| `Authentication:Authority` | HTTPS URL realm-a `rbbh` na odobrenom UAT Keycloaku |
| `Authentication:ClientId` | UAT confidential client, npr. `bc63e0fa` |
| `Authentication:ClientSecret` | Tajna tog klijenta |
| `Apis:BaseUrl` | Odobreni HTTPS 3scale base URL sa završnom kosom crtom |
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
