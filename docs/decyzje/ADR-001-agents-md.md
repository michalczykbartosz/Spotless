# ADR-001: AGENTS.md jako główna instrukcja dla agenta, CLAUDE.md tylko importuje

- Status: przyjęta
- Data: 2026-12-13
- Autor: Adrian

## Kontekst
Zadanie wymaga instrukcji dla agenta opisującej projekt i zasady pracy, a rozwiązanie nie może zależeć od
jednego narzędzia AI. Claude Code czyta `CLAUDE.md`, a Codex, Cursor, Copilot i Gemini CLI – `AGENTS.md`.

## Decyzja
Cała treść instrukcji jest w `AGENTS.md` (otwarty standard). `CLAUDE.md` zawiera tylko import `@AGENTS.md`
i kilka uwag specyficznych dla Claude Code (hooki, subagenci). `AGENTS.md` jest krótki i odsyła do `docs/`
po szczegóły.

## Rozważane alternatywy
- Tylko `CLAUDE.md` – prostsze, ale uzależnia projekt od jednego narzędzia (sprzeczne z poleceniem).
- Dwie pełne kopie (`AGENTS.md` i `CLAUDE.md`) – treści szybko by się rozjechały.
- Cała dokumentacja w jednym pliku instrukcji – zapycha kontekst agenta przy każdej sesji.

## Konsekwencje
- Zmiany zasad robimy w jednym miejscu (`AGENTS.md`), to plik wspólny – zmiany małymi PR-ami.
- Inne narzędzie (np. Codex) zadziała bez dodatkowej konfiguracji instrukcji.
