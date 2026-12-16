# Decyzje (ADR – Architecture Decision Records)

Każda ważniejsza decyzja to osobny plik `ADR-NNN-krotki-opis.md`. Decyzji nie usuwamy – gdy się zmienia,
dodajemy nowy ADR i w starym wpisujemy status „Zastąpiona przez ADR-NNN”.

| ADR | Decyzja | Status | Autor |
|---|---|---|---|
| [001](ADR-001-agents-md.md) | `AGENTS.md` jako główna instrukcja, `CLAUDE.md` tylko importuje | przyjęta | Adrian |
| [002](ADR-002-claude-code.md) | Claude Code jako narzędzie zespołu, treść w otwartych standardach | przyjęta | Adrian |
| [003](ADR-003-dotnet10.md) | Backend na .NET 10 | przyjęta | Adrian |
| [004](ADR-004-blokady-agenta.md) | Blokady agenta w dwóch warstwach: uprawnienia + hook | przyjęta | Bartosz |
| [005](ADR-005-ciaglosc-pracy.md) | Ciągłość pracy: plik stanu na gałąź + hooki SessionStart i Stop | przyjęta | Wiktor |
| [006](ADR-006-b2b-poza-godzinami.md) | Parking firmowy wynajmowany tylko poza godzinami pracy | przyjęta | Oskar |
| [007](ADR-007-front.md) | Technologia frontu – decyzja otwarta | zastąpiona przez ADR-009 | Oskar |
| [008](ADR-008-subagenci.md) | Trzech subagentów: reviewer, tester, analityk-wymagan | przyjęta | Mateusz |
| [009](ADR-009-front-react-vite.md) | Front w React + Vite + TypeScript, mapa MapLibre + OpenFreeMap | przyjęta | Adrian |

## Szablon

```markdown
# ADR-NNN: <tytuł>
- Status: proponowana | przyjęta | odrzucona | zastąpiona przez ADR-NNN | otwarta
- Data: RRRR-MM-DD
- Autor: <imię>

## Kontekst
<jaki problem, jakie ograniczenia>

## Decyzja
<co postanowiliśmy>

## Rozważane alternatywy
- <alternatywa> – dlaczego nie

## Konsekwencje
- <co z tego wynika, plusy i minusy>
```
