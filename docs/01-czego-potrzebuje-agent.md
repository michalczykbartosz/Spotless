# Ustalenia zespołu: czego potrzebuje agent AI, żeby pracować w Spotless

Ustalenia z zadania „przygotowanie projektu do pracy z agentami AI”. Dla każdej potrzeby: co agent musi
wiedzieć lub mieć, gdzie to jest w repozytorium, jaki standard stosujemy i dlaczego.

## Założenia

1. **Agent nie wie nic poza tym, co jest w repo i w rozmowie.** Nie zna naszych ustaleń z zajęć,
   Confluence ani analiz – wszystko, czego potrzebuje, musi być w plikach w repozytorium.
2. **Kontekst jest drogi.** Do instrukcji stałej trafia tylko to, co potrzebne przy każdym zadaniu.
   Wiedza potrzebna czasem (procedury) idzie do skilli, a szczegóły do dokumentacji, do której instrukcja
   tylko odsyła.
3. **Rozwiązanie nie zależy od jednego narzędzia.** Zespół używa Claude Code, ale treść trzymamy
   w otwartych standardach, które czytają też inne narzędzia (Codex, Cursor, Gemini CLI, Copilot).
4. **Bezpieczeństwo jest wymuszone ustawieniami, nie tylko prośbą w instrukcji.**

## Czego potrzebuje agent – i gdzie to dostaje

| # | Potrzeba agenta | Plik / mechanizm | Standard / konwencja | Dlaczego tak |
|---|---|---|---|---|
| 1 | Wiedzieć, czym jest produkt, jaki jest stos, jak budować i testować, jakie są zasady | `AGENTS.md` | **AGENTS.md** – otwarty format instrukcji dla agentów (Linux Foundation / Agentic AI Foundation), czytany natywnie przez Codex, Cursor, Copilot, Gemini CLI | Jeden plik dla wszystkich narzędzi. Krótki (~150 linii), bo trafia do kontekstu przy każdej sesji. |
| 2 | To samo w Claude Code | `CLAUDE.md` z importem `@AGENTS.md` | plik pamięci projektu Claude Code | Claude Code czyta `CLAUDE.md`, nie `AGENTS.md`. Import zamiast kopii – jedna treść, brak rozjazdu. |
| 3 | Rozumieć architekturę i model danych | `docs/03-architektura.md` | arc42-lite: widok ogólny, warstwy, model, przepływ, endpointy | Agent musi wiedzieć, gdzie dopisać kod i czego nie ruszać (moduły innych osób, pliki wspólne). |
| 4 | Znać reguły biznesowe zamiast je zgadywać | `docs/04-wymagania.md` | numeracja RB/WF/KPI z analiz | Najczęstszy błąd agenta to „wymyślona” reguła. Z wyciągiem może sprawdzić RB-03 zamiast zgadywać. |
| 5 | Wiedzieć, jak współpracujemy (gałęzie, PR, commity, migracje) | `docs/05-zasady-wspolpracy.md` | Conventional Commits (uproszczone), `Co-authored-by` (GitHub) | Agent proponuje opisy commitów i PR – muszą być zgodne z zasadami zespołu i wymaganiami prowadzącego. |
| 6 | Wykonywać typowe zadania powtarzalnie i dobrze | `.claude/skills/*/SKILL.md` (5 skilli) | **Agent Skills** (agentskills.io) – folder z `SKILL.md` i frontmatter `name` + `description` | Procedura wczytuje się dopiero, gdy pasuje do zadania (oszczędność kontekstu). Format jest otwarty – te same pliki działają w innych narzędziach po skopiowaniu do ich folderu skilli. |
| 7 | Delegować zadania wymagające osobnego kontekstu (przegląd, testy, zgodność z wymaganiami) | `.claude/agents/*.md` (3 subagentów) | subagenci Claude Code: Markdown + frontmatter (`name`, `description`, `tools`) | Osobny kontekst = główna sesja nie zapycha się logami testów i całym diffem; ograniczone narzędzia (recenzent tylko czyta). |
| 8 | Kontynuować pracę po przerwie | `docs/agent/stan/<gałąź>.md` + hooki `SessionStart` i `Stop` | hooki Claude Code; stan jako Markdown w Gicie | Stan nie może zależeć od historii rozmowy. Plik w repo przeżyje restart, `/clear` i zmianę komputera. Szczegóły: `docs/agent/CIAGLOSC.md`. |
| 9 | Nie zrobić krzywdy: nie czytać danych osobowych z Gita, sekretów, plików spoza projektu; nie pushować | `.claude/settings.json` + hook `guard.mjs` | uprawnienia Claude Code (`deny`/`ask`) + hook `PreToolUse` | Wymóg prowadzącego. Dwie warstwy, bo sama instrukcja w tekście nie jest zabezpieczeniem. Szczegóły: `docs/06-bezpieczenstwo-agenta.md`. |
| 10 | Rozumieć, dlaczego coś jest zrobione tak, a nie inaczej | `docs/decyzje/ADR-*.md` | **ADR** (Architecture Decision Records, format M. Nygarda) | Agent nie „naprawi” świadomej decyzji (np. B2B tylko poza godzinami pracy), jeśli zna jej powód. |
| 11 | Mieć dane testowe i sposób sprawdzenia działania | `/api/dev/seed`, `tests/dane/`, skill `test-swagger` | – | Agent może sam sprawdzić zmianę na działającym API, zamiast tylko „wierzyć”, że działa. |

## Czego świadomie NIE dajemy agentowi

- Historii commitów i konfiguracji Gita – zawierają imiona, nazwiska i e-maile (wymóg prowadzącego).
- Sekretów (`.env`, klucze) i plików spoza projektu.
- Uprawnienia do `git push` – wysyła człowiek, który odpowiada za commit.
- Pełnych analiz indywidualnych (PDF) – są długie; agent dostaje wyciąg w `docs/04-wymagania.md`.

## Jak to sprawdziliśmy

Każdy skill, subagent i ciągłość pracy zostały wypróbowane na projekcie – przebieg i wyniki są w
`docs/testy/` (osobny plik na osobę). Decyzje, które z tego wynikły, są w `docs/decyzje/`.
