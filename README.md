# Spotless – backend (ASP.NET Core 10)

Wspólne REST API dla wersji web i (później) mobilnej. Baza: PostgreSQL + PostGIS.

## Uruchomienie (pierwszy raz)

Potrzebne: .NET 10 SDK, Docker Desktop.

```bash
# 1. baza danych
docker compose up -d

# 2. narzędzie do migracji (raz na komputer)
dotnet tool install --global dotnet-ef

# 3. API
cd src/Spotless.Api
dotnet run
```

Swagger: adres z konsoli + `/swagger` (np. http://localhost:5190/swagger).
W trybie Development baza sama aktualizuje się do najnowszej migracji.

## Frontend

React + Vite + TypeScript w `src/Spotless.Web` (decyzja: `docs/decyzje/ADR-009-front-react-vite.md`).
Potrzebny Node.js 20+. Uruchomienie, struktura i typowe problemy: [`src/Spotless.Web/README.md`](src/Spotless.Web/README.md).

```bash
cd src/Spotless.Web
npm install
npm run dev        # http://localhost:5173 (API: dotnet run --project src/Spotless.Api --launch-profile http)
```

**Pierwsza migracja** – robi ją JEDNA osoba, zaraz po wrzuceniu szkieletu, i commituje do `main`:

```bash
cd src/Spotless.Api
dotnet ef migrations add Init
```

## Struktura

```
src/Spotless.Api/
  Program.cs                  konfiguracja (baza, Swagger) – zmieniać ostrożnie
  Data/
    SpotlessDbContext.cs      lista tabel – wspólne
    Entities/                 encje ze "Schemat bazy danych i encje" (Confluence)
    Configurations/           konfiguracja tabel, plik na obszar
  Modules/
    Search/      Osoba 1 – Wiktor   – wyszukiwanie i rezerwacja
    Owners/      Osoba 2 – Adrian   – właściciel prywatny, kalendarz, kaucja
    Companies/   Osoba 3 – Oskar    – parkingi firmowe B2B
    Access/      Osoba 4 – Bartosz  – szlaban, uprawnienia, dziennik wjazdów
    Support/     Osoba 5 – Mateusz  – zgłoszenia, miejsca zastępcze
```

Każdy pracuje głównie w swoim folderze `Modules/...`. Pliki wspólne (`Program.cs`, `SpotlessDbContext.cs`,
`Data/Entities`) zmieniamy małymi PR-ami i dajemy znać na grupie.

### Nazwy z Confluence → kod

UZYTKOWNIK=`User`, FIRMA=`Company`, POJAZD=`Vehicle`, PARKING=`Parking`, MIEJSCE=`Spot`,
OKNO_DOSTEPNOSCI=`AvailabilityWindow`, REZERWACJA=`Reservation`, PLATNOSC=`Payment`,
ZDJECIE=`Photo`, PUNKT_DOSTEPU=`AccessPoint`, UPRAWNIENIE=`AccessPermission`,
ZDARZENIE_WJAZDU=`EntryEvent`, ZGLOSZENIE=`Incident`.

### Co jest w szkielecie

- projekt ASP.NET Core 10 (.NET 10) z połączeniem do PostgreSQL + PostGIS
- wszystkie encje ze schematu bazy z Confluence + konfiguracja tabel
- Swagger i `/health`
- puste foldery na moduły – logiki, logowania i endpointów jeszcze nie ma

Geografia: `new Point(lng, lat) { SRID = 4326 }` – najpierw długość!

## Praca z gitem

1. `main` = zawsze działający kod. Nie pushujemy do niego bezpośrednio.
2. Gałąź na zadanie: `feature/<krótki-opis>`, np. `feature/uprawnienia-szlaban`.
3. Codziennie wciągaj `main` do swojej gałęzi:
   ```bash
   git checkout main && git pull
   git checkout feature/moja-galaz && git merge main
   ```
4. Gotowe → Pull Request do `main`, ktoś rzuca okiem, merge. GitHub sam sprawdzi, czy się kompiluje.
5. Małe PR-y, często.

### Migracje – najczęstsze źródło konfliktów

- Przed `dotnet ef migrations add NazwaZmiany` zawsze najpierw wciągnij najnowszy `main`.
- Nazwa migracji mówi, co zmienia, np. `AddPermissionPin`.
- Jeśli po merge'u dwie migracje się kłócą: usuń SWOJĄ (`dotnet ef migrations remove`), wciągnij `main`,
  wygeneruj ją jeszcze raz.

## Praca z agentem AI (Claude Code)

- Instrukcja dla agenta: [`AGENTS.md`](AGENTS.md) (Claude Code czyta ją przez [`CLAUDE.md`](CLAUDE.md)).
- Dokumentacja projektowa: [`docs/`](docs/README.md) – architektura, wymagania, zasady współpracy, decyzje (ADR).
- Skille: `.claude/skills/`, subagenci: `.claude/agents/`, blokady i hooki: `.claude/settings.json`, `.claude/hooks/`.
- Stan pracy agenta między sesjami: `docs/agent/stan/<gałąź>.md` – instrukcja w [`docs/agent/CIAGLOSC.md`](docs/agent/CIAGLOSC.md).
- Wymagane dodatkowo: **Node.js 18+** (hooki agenta).

## Do ustalenia w grupie

- ~~front: Blazor czy React/Vue~~ – ustalone: React + Vite (ADR-009)
- kto robi wspólne rzeczy: logowanie i role (tokeny, Argon2, 2FA, Google/Apple)
