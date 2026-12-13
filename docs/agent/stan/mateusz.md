# Stan pracy – gałąź `mateusz`

> Plik czyta agent na starcie każdej sesji (hook SessionStart). Agent aktualizuje go po każdym kroku.
> Instrukcja: `docs/agent/CIAGLOSC.md`.

**Ostatnia aktualizacja:** 2026-12-13 14:00
**Osoba / moduł:** Mateusz – Modules/Support

## Bieżące zadanie
Zadanie „przygotowanie projektu do pracy z agentami AI”: przetestować w Claude Code elementy, za które
odpowiadam, i zapisać przebieg, wyniki oraz poprawki w `docs/testy/mateusz.md`.

## Zrobione
- Przygotowano subagentów `reviewer`, `tester`, `analityk-wymagan` (`.claude/agents/`), ADR-008.
- Przygotowano `docs/04-wymagania.md`, `docs/05-zasady-wspolpracy.md`, skill `test-swagger` i obraz testowy `tests/dane/miejsce-zajete.jpg`.

## W toku
- (nic)

## Następny krok
1. Wykonać testy 1–7 z `docs/testy/mateusz.md` (skill `test-swagger`, trzej subagenci) i wpisać wyniki.

## Decyzje i ustalenia z użytkownikiem
- Wszyscy używamy Claude Code na Windows, hooki w Node.js (ADR-002, ADR-005).

## Otwarte pytania / blokery
- (brak)
