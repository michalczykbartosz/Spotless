# Architektura systemu

## Widok ogólny

```
 [Front web – nieustalony, ADR-007]   [Aplikacja mobilna – później]   [Kontroler szlabanu / kamera LPR]
                 \                              |                               /
                  \_____________ REST / JSON (wspólne API) ___________________/
                                         |
                         ┌──────────── Spotless.Api (ASP.NET Core, .NET 10) ────────────┐
                         │ Program.cs – rejestracja modułów, Swagger, CORS, /health      │
                         │                                                              │
                         │  Search    Owners    Companies    Access    Support          │
                         │  (Wiktor)  (Adrian)  (Oskar)      (Bartosz) (Mateusz)        │
                         │      \        |          |           |         /             │
                         │       \_______ Data: SpotlessDbContext (EF Core) ___/         │
                         └──────────────────────────────┬───────────────────────────────┘
                                                        │ Npgsql + NetTopologySuite
                                          PostgreSQL 16 + PostGIS (Docker: spotless-db)
```

**Styl:** modularny monolit. Jeden projekt API i jedna baza, ale kod podzielony na moduły według osób
i etapów procesu. Uzasadnienie: 5 osób, jeden semestr, wspólny model danych (rezerwacja przechodzi przez
wszystkie moduły) – mikroserwisy dałyby koszt bez korzyści, a moduły dają każdemu własny obszar pracy
bez konfliktów w Gicie.

## Warstwy w module

| Warstwa | Pliki | Zasada |
|---|---|---|
| Rejestracja | `<Nazwa>Module.cs` | `Add<Nazwa>Module(services, configuration)` wywoływane w `Program.cs` |
| Konfiguracja | `<Nazwa>Options.cs` | wartości biznesowe z `appsettings.json`, sekcja = `SectionName` |
| API | `*Controller.cs`, `*Dtos.cs` | cienkie kontrolery, DTO jako `record`, wyjątki modułu → kody HTTP |
| Logika z bazą | `*Service.cs` | EF Core, `CancellationToken`, wyjątek modułu z kodem HTTP |
| Czysta logika | `*Rules.cs`, `GateDecision.cs`, `PlateNumber.cs` | bez bazy i HTTP – testowana w `tests/` |

Wspólne elementy: `CurrentUser` (Support) – kto wysyła żądanie (docelowo token, dziś w Development nagłówek
`X-User-Id`); logowanie i role – jeszcze nie zrobione (TODO w `Program.cs`).

## Model danych (najważniejsze encje)

Nazwy z Confluence → kod: UZYTKOWNIK=`User`, FIRMA=`Company`, POJAZD=`Vehicle`, PARKING=`Parking`,
MIEJSCE=`Spot`, OKNO_DOSTEPNOSCI=`AvailabilityWindow`, REZERWACJA=`Reservation`, PLATNOSC=`Payment`,
ZDJECIE=`Photo`, PUNKT_DOSTEPU=`AccessPoint`, UPRAWNIENIE=`AccessPermission`, ZDARZENIE_WJAZDU=`EntryEvent`,
ZGLOSZENIE=`Incident`.

```
Company (firma) albo User (właściciel prywatny) 1─* Parking 1─* Spot 1─* AvailabilityWindow
                                                     │          (Kind: Available/Blocked, Source: Owner/CompanyRule)
                                                     │
User (kierowca) 1─* Vehicle                          └─* Reservation (Type: Rental/EmployeeAssignment/Replacement,
                                                            │  Status: PendingPayment→Paid→Active→Completed/Cancelled/Expired)
                                                            ├─* Payment (Charge, DepositHold, DepositRelease, Penalty, Refund, Payout)
                                                            ├─* Photo (CheckIn, CheckOut, Incident)
                                                            ├── AccessPermission (działa na wszystkich punktach dostępu parkingu)
                                                            └─* Incident (SpotOccupied, Damage, Overstay) → rezerwacja zastępcza
Parking 1─* AccessPoint (LPR / PIN / App) 1─* EntryEvent (dziennik tylko do dopisywania, opcjonalnie z uprawnieniem)
```

- Lokalizacja: `geography (point, 4326)` z indeksem GiST; w kodzie `new Point(lng, lat) { SRID = 4326 }`.
- Czas: `DateTimeOffset` (UTC w bazie), reguły lokalne w strefie `Europe/Warsaw`.
- Okna dostępności z obu źródeł (właściciel, reguła firmy) są w jednej tabeli – wyszukiwarka (Search)
  i dobór miejsc zastępczych (Support) czytają je tak samo.

## Przepływ głównego procesu

1. **Podaż:** właściciel dodaje miejsce i okna (Owners) albo firma ustawia regułę poza godzinami pracy
   (Companies) → `AvailabilityWindow`.
2. **Rezerwacja:** kierowca szuka (Search: dostępność, bufor, cena łączna) → rezerwacja + płatność i kaucja.
3. **Wjazd:** po opłaceniu Access tworzy `AccessPermission`; kontroler decyduje (`GateDecisionRules`:
   okno wjazdu, próg pewności LPR, jeden wjazd naraz), każde zdarzenie trafia do `EntryEvent`.
4. **Wyjątek:** miejsce zajęte → Support: zgłoszenie ze zdjęciem i GPS → do 3 miejsc zastępczych →
   rezerwacja zastępcza 0 zł + zwrot.
5. **Zakończenie:** check-out, rozliczenie kaucji i kar (Owners).

## Endpointy (stan na gałęzi `main`)

| Moduł | Metoda i adres | Opis |
|---|---|---|
| Search | `GET /api/search` | wolne miejsca w pobliżu celu (lat, lng, from, to, radiusM, type, vehicleHeightCm) |
| Owners | `POST /api/spots`, `GET /api/owners/me/spots`, `PUT /api/spots/{id}` | moje miejsca właściciela |
| Companies | `POST/GET/DELETE /api/companies/{companyId}/off-hours-rule` | reguła udostępniania poza godzinami pracy |
| Access | `POST/DELETE /api/reservations/{reservationId}/access-permission` | uprawnienie wjazdu |
| Access | `POST /api/access-points`, `GET /api/access-points/{id}`, `GET /api/parkings/{parkingId}/access-points`, `GET /api/access-points/{id}/permissions` | punkty dostępu |
| Access | `POST/GET /api/access-points/{accessPointId}/events` | dziennik wjazdów i decyzja szlabanu |
| Support | `POST /api/reservations/{id}/incidents`, `GET /api/incidents/{id}/proposals`, `POST /api/incidents/{id}/accept` | zgłoszenie „miejsce zajęte” |
| Support | `GET /api/support/incidents/open`, `GET /api/support/kpi` | konsola konsultanta, KPI |
| Dev | `POST /api/dev/seed`, `/api/dev/reservation`, `/api/dev/reset`, `POST /api/dev/access-demo` | dane testowe (tylko Development) |
| Wspólne | `GET /health`, `/swagger` | zdrowie i dokumentacja API |

Nowy endpoint dopisuje do tej tabeli osoba, która go dodała (skill `nowy-endpoint`).

## Infrastruktura i jakość

- Lokalnie: `docker compose up -d` (PostGIS 16-3.4), API `dotnet run --project src/Spotless.Api`;
  w Development migracje wykonują się przy starcie.
- CI: GitHub Actions `build.yml` – `dotnet build` + `dotnet test` (Release) na każdy PR i push do `main`.
- Hasło do bazy w `appsettings.json`/`docker-compose.yml` to wyłącznie lokalna baza deweloperska; prawdziwe
  sekrety nigdy nie trafiają do repo (`.env` jest w `.gitignore`).

## Otwarte decyzje architektoniczne

- Technologia frontu (Blazor vs React/Vue, mapa MapLibre + OpenFreeMap) – ADR-007.
- Logowanie i role (tokeny, Argon2, 2FA, Google/Apple) – kto i kiedy.
- Operator płatności i preautoryzacja kaucji (ważność ~7 dni) – wpływa na horyzont rezerwacji (`docs/04-wymagania.md`).
