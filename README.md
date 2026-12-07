# Spotless – backend (ASP.NET Core 8)

Wspólne REST API dla wersji web i (później) mobilnej. Baza: PostgreSQL + PostGIS.

## Uruchomienie (pierwszy raz)

Potrzebne: .NET 8 SDK, Docker Desktop.

```bash
# 1. baza danych
docker compose up -d

# 2. narzędzie do migracji (raz na komputer)
dotnet tool install --global dotnet-ef --version 8.0.11

# 3. API
cd src/Spotless.Api
dotnet run
```

Swagger: adres z konsoli + `/swagger` (np. http://localhost:5190/swagger).
W trybie Development baza sama aktualizuje się do najnowszej migracji.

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

- projekt ASP.NET Core 8 z połączeniem do PostgreSQL + PostGIS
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

## Do ustalenia w grupie

- front: Blazor czy React/Vue (mapa: MapLibre + OpenFreeMap)
- kto robi wspólne rzeczy: logowanie i role (tokeny, Argon2, 2FA, Google/Apple)
