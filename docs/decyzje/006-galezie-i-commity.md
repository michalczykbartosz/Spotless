# 006. Praca na gałęziach, Pull Requesty i konwencja commitów

- **Status:** przyjęta
- **Data:** 2026-12-07
- **Autor:** Mateusz Karpiuk

## Kontekst

Pięć osób pracuje równolegle w jednym repozytorium. Bez zasad zmiany nadpisują się, a migracje bazy danych się kłócą. Prowadzący ocenia też wkład każdej osoby na podstawie historii commitów.

## Decyzja

- Gałąź `main` zawsze zawiera działający kod; zmiany trafiają do niej tylko przez Pull Request.
- Każda osoba pracuje na własnej gałęzi i regularnie wciąga do niej `main`.
- Commity według Conventional Commits: `feat:`, `fix:`, `docs:`, `refactor:`, `test:`, `chore:`; po angielsku, w trybie rozkazującym.
- Praca wspólna: na końcu opisu commita, po pustej linii, linia `Co-authored-by: Imię Nazwisko <e-mail>` dla każdej współpracującej osoby.
- Migracje bazy: przed `dotnet ef migrations add` zawsze aktualny `main`; przy konflikcie usuwamy swoją migrację i generujemy ją ponownie.
- GitHub Actions przy każdym PR buduje projekt i uruchamia testy.

## Rozważane alternatywy

- **Wszyscy na `main`** – najprostsze, ale ciągłe konflikty i brak przeglądu zmian.
- **Osobna gałąź na każde zadanie** – czystsza historia, ale więcej pracy z gałęziami dla 5 osób.

## Uzasadnienie

Jedna gałąź na osobę to kompromis prostoty i bezpieczeństwa. Konwencja commitów pozwala szybko odczytać historię i wkład każdego.

## Konsekwencje

- Pliki wspólne (`Program.cs`, `SpotlessDbContext.cs`, migracje) zmieniamy małymi PR-ami.
- Każdy moduł ma własny folder (`Modules/<moduł>`), co ogranicza konflikty.
