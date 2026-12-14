# Testy rozwiązania „projekt AI-friendly”

Zadanie wymaga wypróbowania na projekcie **każdego skilla, każdego subagenta i ciągłości pracy** oraz
zapisania przebiegu, wyników i wprowadzonych poprawek. Każda osoba prowadzi własny protokół (osobny plik –
brak konfliktów przy merge'u):

| Plik | Co testuje | Osoba |
|---|---|---|
| [adrian.md](adrian.md) | skill `migracja-ef`, instrukcja `AGENTS.md`/`CLAUDE.md` | Adrian |
| [bartosz.md](bartosz.md) | skill `nowy-endpoint`, blokady agenta | Bartosz |
| [wiktor.md](wiktor.md) | skill `test-reguly`, ciągłość pracy | Wiktor |
| [oskar.md](oskar.md) | skill `przygotuj-pr` | Oskar |
| [mateusz.md](mateusz.md) | skill `test-swagger`, subagenci `reviewer`, `tester`, `analityk-wymagan` | Mateusz |

## Jak prowadzić test (wspólna procedura)

1. Uruchom Claude Code w głównym folderze repo, na swojej gałęzi, z aktualnym `main` wciągniętym do gałęzi.
2. Wpisz polecenie z protokołu **dokładnie** (żeby dało się powtórzyć test).
3. Zapisz: co agent zrobił (skrót), czy użył właściwego skilla/subagenta, wynik (✅/❌), czas.
4. Jeśli coś nie zadziałało: popraw skill / subagenta / hook, opisz poprawkę w sekcji „Poprawki” i powtórz test.
5. Commituj protokół razem z poprawką – z historii będzie widać, co poprawiono.

Weryfikacja, czy agent użył skilla: Claude Code pokazuje w rozmowie wywołanie `Skill(<nazwa>)`, a subagenta –
`Task`/`Agent(<nazwa>)`. Skille można też wywołać wprost: `/migracja-ef`, `/test-reguly` itd.

## Testy automatyczne hooków

```bash
node --test .claude/hooks/guard.test.mjs .claude/hooks/session-start.test.mjs
```

| Data | Środowisko | Wynik | Kto |
|---|---|---|---|
| 2026-12-13 | Linux, Node 22 (przygotowanie rozwiązania) | 13/13 testów ✅ (6 testów blokad, ~40 przypadków; 7 testów ciągłości) | Adrian |
| | Windows, Node … (komputer zespołu) | | |

Przy przygotowaniu sprawdzono też ręcznie wywołanie skryptów tak, jak robi to Claude Code (JSON na wejściu):
`git log -3` → `deny` z powodem, `git push origin adrian` → `ask`, odczyt `AGENTS.md` → przepuszczony,
SessionStart bez pliku stanu → polecenie utworzenia z szablonu, Stop przy zmianach bez stanu → `block`.
