# CLAUDE.md

Główna instrukcja projektu jest w `AGENTS.md` (wspólna dla wszystkich narzędzi AI). Claude Code wczytuje ją
przez import poniżej – nie powielaj tu jej treści.

@AGENTS.md

## Uwagi tylko dla Claude Code

- Stan pracy dostajesz na starcie sesji z hooka `.claude/hooks/session-start.mjs` (także po `/clear`
  i po kompaktowaniu kontekstu). Hook `.claude/hooks/stop-check.mjs` przypomni Ci o aktualizacji pliku stanu,
  jeśli zmienisz pliki, a go nie uaktualnisz.
- Blokady (historia Gita, sekrety, pliki spoza projektu, push) są w `.claude/settings.json` i
  `.claude/hooks/guard.mjs`. Prywatne ustawienia zapisuj w `.claude/settings.local.json` (nie trafia do repo).
- Skille: `.claude/skills/`, subagenci: `.claude/agents/`. Przy dłuższym zadaniu użyj subagenta `tester`
  do builda i testów, a przed PR subagenta `reviewer`.
