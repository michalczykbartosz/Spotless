# ADR-005: Ciągłość pracy – plik stanu na gałąź + hooki SessionStart i Stop

- Status: przyjęta
- Data: 2026-12-13
- Autor: Wiktor

## Kontekst
Wymagania: nowa sesja na tym samym komputerze (nowe okno, restart, `/clear`, pełny kontekst) kontynuuje pracę
bez tłumaczenia; stan nie zależy od historii rozmowy; agent zna stan od początku sesji bez przypominania.
Każdy z nas pracuje na swojej gałęzi.

## Decyzja
1. Stan pracy to plik Markdown w repo: `docs/agent/stan/<gałąź>.md` (szablon `_SZABLON.md`): bieżące zadanie,
   zrobione, w toku, następny krok, decyzje, otwarte pytania.
2. Hook `SessionStart` (`startup|resume|clear|compact`) wkleja ten plik i listę niezacommitowanych zmian do
   kontekstu – agent zna stan od pierwszej wiadomości.
3. `AGENTS.md` §1 nakazuje aktualizację po każdym kroku; hook `Stop` blokuje zakończenie odpowiedzi, jeśli
   po zmianach w plikach stan nie został zaktualizowany (z ochroną przed pętlą `stop_hook_active`).

## Rozważane alternatywy
- Jeden wspólny plik `PROGRESS.md` – konflikty przy merge'u 5 gałęzi.
- Wbudowana pamięć narzędzia (auto memory, `--resume`) – zależy od historii rozmowy i konkretnego
  narzędzia, nie jest w repo, nie przechodzi na inny komputer; nie spełnia wymagania.
- Plik stanu poza Gitem (`.gitignore`) – przepadłby przy zmianie komputera i nie byłby widoczny dla zespołu.
- Tylko instrukcja „przeczytaj plik stanu” w `AGENTS.md` bez hooka – agent mógłby tego nie zrobić;
  wymaganie „zna stan od początku sesji” spełnia dopiero automatyczne wklejenie.

## Konsekwencje
- Plik stanu commitujemy razem ze zmianami; każdy edytuje tylko swój.
- Hooki wymagają Node.js i zaufania do folderu w Claude Code.
- Rozwiązanie nie zależy od jednego narzędzia: inne agenty (Copilot, Codex, Cursor) korzystają z tego samego
  pliku stanu dzięki instrukcji w `AGENTS.md`, ale bez automatycznego wklejenia i bez kontroli hooka `Stop`.
- Testy: `.claude/hooks/session-start.test.mjs`; instrukcja: `docs/agent/CIAGLOSC.md`.
