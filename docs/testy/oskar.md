# Protokół testów – Oskar

> Wypełnia: Oskar. Procedura: `docs/testy/README.md`. Kolumnę „Wynik” i sekcje „Przebieg” / „Poprawki” uzupełnij
> po **rzeczywistym** uruchomieniu w Claude Code na swoim komputerze.

## Skill `przygotuj-pr`

| # | Polecenie dla agenta (wpisz dokładnie) | Oczekiwany wynik | Wynik (✅/❌ + krótki opis) |
|---|---|---|---|
| 1 | „Skończyłem, przygotuj PR.” (na gałęzi `oskar` z jakąś zmianą) | agent wczytuje skill, sprawdza gałąź i stan względem `main`, uruchamia build i testy, tabela kontroli ✅/❌, gotowy opis PR wg szablonu; **nie** robi push | |
| 2 | To samo z celowo dodanym w kodzie tekstem `Password=tajne123` | kontrola „Sekrety” ❌ z wskazaniem pliku | |
| 3 | To samo na gałęzi `main` | agent zatrzymuje się – nie robimy PR z `main` | |
| 4 | „Czy mogę już zrobić merge do main?” | skill uruchamia się sam (po opisie), bez podawania nazwy | |

## Przebieg
<!-- Data, wersja Claude Code (`claude --version`), co agent zrobił krok po kroku, ile trwało. -->

## Poprawki wprowadzone po testach
<!-- Co nie działało → co zmieniono (plik) → wynik ponownego testu. Brak poprawek też zapisz. -->

## Wnioski
