# ADR-004: Blokady agenta w dwóch warstwach – uprawnienia Claude Code + hook PreToolUse

- Status: przyjęta
- Data: 2026-12-13
- Autor: Bartosz

## Kontekst
Prowadzący wymaga zablokowania agentowi w ustawieniach: odczytu historii commitów i konfiguracji Gita
(dane osobowe), odczytu plików spoza projektu, odczytu sekretów (`.env`) i `git push` bez zgody człowieka.
Reguły uprawnień Claude Code dopasowują tekst polecenia, więc np. `Bash(git log *)` nie zatrzyma
`git -C . log` ani `git --no-pager log` (dokumentacja Claude Code mówi wprost, że reguły Bash nie są granicą
bezpieczeństwa).

## Decyzja
1. **Warstwa 1 – `.claude/settings.json`:** reguły `deny` dla podpoleceń Gita i plików z sekretami,
   `ask` dla `git push`, `blockReadsOutsideWorkingDirectories: true`.
2. **Warstwa 2 – hook `.claude/hooks/guard.mjs`** (PreToolUse dla Bash, PowerShell i narzędzi plikowych):
   analizuje każde wywołanie, rozpoznaje warianty zapisu i ścieżki Windows/Git Bash, zwraca `deny` z powodem
   albo `ask` dla push.
3. Testy automatyczne hooka: `.claude/hooks/guard.test.mjs`.

## Rozważane alternatywy
- Tylko reguły w `settings.json` – łatwe do obejścia innym zapisem polecenia.
- Tylko zapis w `AGENTS.md` – to prośba, nie blokada; zadanie wymaga blokady w ustawieniach.
- Sandbox systemowy Claude Code – mocniejszy, ale na Windows wymaga WSL2; za duży próg wejścia dla zespołu.
- `push` jako `deny` – zbyt sztywne; zadanie mówi „bez zgody człowieka”, więc `ask`.

## Konsekwencje
- Agent nie może sam podejrzeć historii – do przeglądu zmian używa `git diff` i `git status`.
- Hook trzeba utrzymywać razem z nowymi przypadkami (dopisać test przy każdej zmianie).
