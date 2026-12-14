---
name: migracja-ef
description: Dodaje migrację EF Core do bazy Spotless (PostgreSQL + PostGIS) tak, żeby nie kłóciła się z migracjami innych osób. Użyj, gdy zmieniasz encję w Data/Entities lub konfigurację w Data/Configurations, albo gdy użytkownik prosi o migrację, nową kolumnę, nową tabelę, indeks lub zmianę typu pola.
---

# Migracja EF Core w Spotless

Autor skilla: Adrian (moduł Owners). Migracje są najczęstszym źródłem konfliktów w zespole, bo wszyscy
dzielą jeden `SpotlessDbContextModelSnapshot.cs`. Ten skill prowadzi przez bezpieczną ścieżkę.

## Zasady, których nie łamiesz

- Nie edytujesz i nie usuwasz migracji, które są już na `main`. Zmiana = nowa migracja.
- Jedna zmiana modelu = jedna migracja z nazwą mówiącą, co robi.
- Nie robisz `git pull`, `git merge` ani `git push` sam – prosisz o to człowieka.
- Pliki wspólne (`Data/**`, `SpotlessDbContext.cs`) zmieniasz tylko po potwierdzeniu użytkownika (AGENTS.md §4).

## Kroki

### 1. Sprawdź punkt wyjścia
1. `git status` – drzewo robocze powinno być czyste albo zawierać tylko Twoją zmianę modelu.
2. `git fetch origin` i ponownie `git status -sb`. Jeśli gałąź jest **za** `origin/main` (behind), zatrzymaj
   się i poproś użytkownika: „Najpierw wciągnij najnowszy main: `git merge origin/main`”. Migracja zrobiona na
   starym `main` prawie na pewno da konflikt w snapshocie.
3. Sprawdź listę istniejących migracji: `ls src/Spotless.Api/Data/Migrations`.

### 2. Zmień model
1. Encja: `src/Spotless.Api/Data/Entities/<Plik>.cs` (nazwy wg słownika Confluence → kod w `README.md`).
2. Konfiguracja: `src/Spotless.Api/Data/Configurations/<Obszar>Configuration.cs` – jeden plik na obszar.
3. Geografia zawsze jako `geography (point, 4326)` z indeksem `gist` (wzór: `ParkingConfiguration.cs`).
   W kodzie: `new Point(lng, lat) { SRID = 4326 }` – najpierw długość.
4. Enumy dopisuj na końcu istniejących wartości (nie zmieniaj kolejności – zmieniłoby to zapisane dane).
5. Nowa tabela → dopisz `DbSet<>` w `SpotlessDbContext.cs`.

### 3. Zbuduj i wygeneruj migrację
```bash
dotnet build Spotless.sln
dotnet ef migrations add <Nazwa> --project src/Spotless.Api
```
Nazwa w PascalCase, opisowa: `AddSpotPhotoUrl`, `AddPermissionPin`, `RenameDepositToDepositAmount`,
`CreateCompanyHolidays`. Zła: `Update1`, `Fix`, `Migration2`.

Jeśli `dotnet ef` nie istnieje: poproś użytkownika o `dotnet tool install --global dotnet-ef`.

### 4. Przejrzyj wygenerowany kod (obowiązkowo)
Otwórz nowy plik `Data/Migrations/<data>_<Nazwa>.cs` i sprawdź:
- `Up()` zawiera **tylko** Twoją zmianę. Jeśli widzisz zmiany cudzych tabel – snapshot był nieaktualny →
  usuń migrację (krok 6) i wróć do kroku 1.
- Nie ma niezamierzonego `DropTable` / `DropColumn` (utrata danych). Zmiana nazwy kolumny ma być
  `RenameColumn`, nie para Drop + Add – EF Core nie zawsze rozpozna zmianę nazwy, wtedy zamień ręcznie
  w `Up()` parę `DropColumn` + `AddColumn` na `migrationBuilder.RenameColumn(name: "Stara", table: "Tabela",
  newName: "Nowa")` (i odwrotnie w `Down()`) i powiedz o tym użytkownikowi.
- Nowa kolumna `NOT NULL` w tabeli z danymi ma wartość domyślną (`defaultValue:`) albo jest nullowalna.
- `Down()` odwraca dokładnie `Up()`.

### 5. Zastosuj i przetestuj
1. Baza musi działać: `docker compose up -d`.
2. `dotnet ef database update --project src/Spotless.Api` (albo uruchom API w Development – migruje się samo).
3. `dotnet build Spotless.sln` i `dotnet test Spotless.sln` – wszystko zielone.

### 6. Gdy coś pójdzie nie tak
- Migracja jeszcze **nie** jest na `main` i trzeba ją poprawić:
  `dotnet ef migrations remove --project src/Spotless.Api` (usuwa ostatnią migrację i cofa snapshot).
  Jeśli była już zastosowana lokalnie: najpierw `dotnet ef database update <PoprzedniaMigracja> --project src/Spotless.Api`.
- Konflikt w `SpotlessDbContextModelSnapshot.cs` po merge'u `main`: usuń **swoją** migrację (`migrations
  remove`), przyjmij wersję snapshotu z `main`, wygeneruj migrację ponownie (krok 3).

### 7. Zakończ
1. Zaktualizuj plik stanu `docs/agent/stan/<gałąź>.md` (co dodano, nazwa migracji).
2. Zaproponuj użytkownikowi opis commita, np.:
   `feat(db): migracja AddSpotPhotoUrl – zdjęcie referencyjne miejsca`
3. Przypomnij, że w PR trzeba zaznaczyć „tak – zrobiona na najnowszym main” (`.github/pull_request_template.md`).
