# ADR-002: Claude Code jako narzędzie zespołu, treść w otwartych standardach

- Status: przyjęta
- Data: 2026-12-13
- Autor: Adrian

## Kontekst
Zespół (5 osób, Windows) musi mieć działające skille, subagentów, ciągłość pracy i blokady. Narzędzia różnią
się formatem ustawień, hooków i folderów skilli (np. Claude Code: `.claude/skills/`, Gemini CLI i Codex:
`.agents/skills/`). Utrzymywanie konfiguracji dla kilku narzędzi naraz podwaja pracę i testy.

## Decyzja
Wszyscy używamy **Claude Code**. Konfigurację wykonawczą (ustawienia, hooki, subagenci) robimy tylko dla
niego, ale **treść** trzymamy w otwartych formatach: instrukcja w `AGENTS.md`, skille w formacie Agent Skills
(`SKILL.md` z `name` i `description`), dokumentacja w Markdown, hooki jako zwykłe skrypty Node.js
czytające JSON ze standardowego wejścia.

## Rozważane alternatywy
- Konfiguracja równolegle dla Claude Code i Gemini CLI – rozważana; odrzucona, bo zespół korzysta z jednego
  narzędzia, a polityki workspace w Gemini CLI na razie nie działają (trzeba by konfigurować każdy komputer).

## Konsekwencje
- Przejście na inne narzędzie = skopiowanie folderów skilli do jego katalogu i podpięcie tych samych skryptów
  hooków w jego ustawieniach; instrukcja (`AGENTS.md`) działa od razu.
- Hooki wymagają Node.js na każdym komputerze (Node 18+).
