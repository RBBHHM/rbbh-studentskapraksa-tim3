# OCP backend i IIS frontend

Backend i frontend objavljuju se zasebno. OCP image gradi se iz `Backend/Dockerfile`, s korijenom repozitorija kao Docker kontekstom. CodeQL koristi `CollateralAppraisal.slnx` i `NuGet.config` iz korijena. Konfiguraciju SQL Servera, Keycloaka i spremišta dokumenata osiguravaju OCP ConfigMap i Secret resursi.

Na Windowsu pokrenite `scripts/Publish-FrontendIis.ps1` za IIS paket. Paket sadrži Blazor Interactive Server aplikaciju i `web.config`. IIS host zahtijeva .NET 10 Hosting Bundle i Blazor SignalR. Frontend obavlja serversku Keycloak prijavu i poziva backend kroz konfigurirani 3scale URL.

Postavke i UAT provjera opisane su u [uputama za frontend](../../Frontend/README.md).
