# Stan pracy – gałąź `bartosz`

> Plik czyta agent na starcie każdej sesji (hook SessionStart). Agent aktualizuje go po każdym kroku.
> Instrukcja: `docs/agent/CIAGLOSC.md`.

**Ostatnia aktualizacja:** 2026-12-13 14:00
**Osoba / moduł:** Bartosz – Modules/Access

## Bieżące zadanie
Zadanie „przygotowanie projektu do pracy z agentami AI”: przetestować w Claude Code elementy, za które
odpowiadam, i zapisać przebieg, wyniki oraz poprawki w `docs/testy/bartosz.md`.

## Zrobione
- Przygotowano blokady agenta: `.claude/settings.json`, hook `.claude/hooks/guard.mjs` z testami, `docs/06-bezpieczenstwo-agenta.md`, ADR-004.
- Przygotowano skill `nowy-endpoint`.

## W toku
- (nic)

## Następny krok
1. Uruchomić `node --test .claude/hooks/guard.test.mjs` na Windows i wpisać wynik.
2. Wykonać testy 1–8 z `docs/testy/bartosz.md` (skill `nowy-endpoint`, blokady).

## Decyzje i ustalenia z użytkownikiem
- Wszyscy używamy Claude Code na Windows, hooki w Node.js (ADR-002, ADR-005).

## Otwarte pytania / blokery
- (brak)
