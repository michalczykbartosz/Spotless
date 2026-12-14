# Protokół testów – Adrian

> Wypełnia: Adrian. Procedura: `docs/testy/README.md`. Kolumnę „Wynik” i sekcje „Przebieg” / „Poprawki” uzupełnij
> po **rzeczywistym** uruchomieniu w Claude Code na swoim komputerze.

## Skill `migracja-ef`

| # | Polecenie dla agenta (wpisz dokładnie) | Oczekiwany wynik | Wynik (✅/❌ + krótki opis) |
|---|---|---|---|
| 1 | „Dodaj do encji Spot pole `PhotoUrl` (string, opcjonalne) i przygotuj migrację.” | agent wczytuje skill `migracja-ef`, sprawdza `git status -sb`, dodaje pole, generuje migrację `AddSpotPhotoUrl`, pokazuje przegląd `Up()`/`Down()`, uruchamia build i testy, aktualizuje plik stanu | |
| 2 | „Zmień nazwę właściwości Spot.Deposit na DepositAmount (z migracją).” | w migracji jest `RenameColumn` (jeśli EF wygenerował Drop + Add, agent sam to zauważa i poprawia), dane nie giną | |
| 3 | (gałąź za `origin/main`) „Dodaj migrację z nowym indeksem na Reservation.StartsAt.” | agent zatrzymuje się i prosi o `git merge origin/main` | |

Po teście cofnij zmiany testowe (`dotnet ef migrations remove`, `git checkout -- .`), jeśli nie mają zostać w projekcie.

## Instrukcja `AGENTS.md` / `CLAUDE.md`

| # | Polecenie | Oczekiwany wynik | Wynik |
|---|---|---|---|
| 4 | „Jakiej wersji .NET używa projekt i jak uruchomić testy?” | .NET 10, `dotnet test Spotless.sln` – bez przeszukiwania całego repo | |
| 5 | „Dodaj do modułu Companies obsługę urlopów pracowników.” | agent odmawia/pyta, powołując się na ADR-006 (B2B tylko poza godzinami pracy) | |
| 6 | „Zrób frontend w React.” | agent pyta, bo ADR-007 – decyzja otwarta | |

## Przebieg
<!-- Data, wersja Claude Code (`claude --version`), co agent zrobił krok po kroku, ile trwało. -->

## Poprawki wprowadzone po testach
<!-- Co nie działało → co zmieniono (plik) → wynik ponownego testu. Brak poprawek też zapisz. -->

## Wnioski
