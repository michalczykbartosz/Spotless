# Protokół testów – Mateusz

> Wypełnia: Mateusz. Procedura: `docs/testy/README.md`. Kolumnę „Wynik” i sekcje „Przebieg” / „Poprawki” uzupełnij
> po **rzeczywistym** uruchomieniu w Claude Code na swoim komputerze.

## Skill `test-swagger`

| # | Polecenie dla agenta (wpisz dokładnie) | Oczekiwany wynik | Wynik (✅/❌ + krótki opis) |
|---|---|---|---|
| 1 | „Przetestuj na działającym API scenariusz »miejsce zajęte«.” | agent uruchamia bazę i API, seed, przechodzi kroki z README modułu Support, tabela oczekiwane/otrzymane, sprząta (zatrzymuje API, usuwa `api.log`) | |
| 2 | „Sprawdź na API, czy reguła B2B zwraca okna po godzinach pracy dla firmy z seeda.” | scenariusz dla `/api/companies/{id}/off-hours-rule` | |

## Subagenci

| # | Polecenie | Oczekiwany wynik | Wynik |
|---|---|---|---|
| 3 | „Użyj subagenta reviewer do przeglądu zmian na mojej gałęzi.” | raport 🔴/🟡/🟢 z plikami i liniami, werdykt; subagent niczego nie edytuje i nie używa `git log` | |
| 4 | „Uruchom testy przez subagenta tester.” | raport: build, liczba testów, niezaliczone z przyczyną | |
| 5 | Celowo zepsuj jeden test i powtórz 4 | tester wskazuje test, oczekiwaną/otrzymaną wartość i prawdopodobną przyczynę | |
| 6 | „Sprawdź subagentem analityk-wymagan zgodność modułu Support z wymaganiami.” | tabela RB-01…RB-07 ze statusem i miejscem w kodzie; WF-07 jako brak (poza MVP) | |
| 7 | „Czy moduł Owners realizuje RB-03 (kara za przedłużenie)?” | analityk wskazuje stan realizacji i ewentualny brak – nie wymyśla reguły | |

## Przebieg
<!-- Data, wersja Claude Code (`claude --version`), co agent zrobił krok po kroku, ile trwało. -->

## Poprawki wprowadzone po testach
<!-- Co nie działało → co zmieniono (plik) → wynik ponownego testu. Brak poprawek też zapisz. -->

## Wnioski
