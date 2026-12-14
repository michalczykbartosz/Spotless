# Stan pracy – gałąź `wiktor`

> Plik czyta agent na starcie każdej sesji (hook SessionStart). Agent aktualizuje go po każdym kroku.
> Instrukcja: `docs/agent/CIAGLOSC.md`.

**Ostatnia aktualizacja:** 2026-12-14
**Osoba / moduł:** Wiktor – Modules/Search

## Bieżące zadanie
Dwa zadania z zajęć: „PRD i SRS” (moje sekcje: PRD 3, SRS 5, decyzje 002 i 007) oraz „przygotowanie projektu
do pracy z agentami AI” (moje: ciągłość pracy i skill `test-reguly`). Gotowe, gdy wszystko jest w `main`,
a protokół `docs/testy/wiktor.md` ma prawdziwe wyniki.

## Zrobione
- Wyszukiwarka `GET /api/search` (WF-01, WF-02) – zmergowana do `main` (PR #5).
- Pliki z paczek skopiowane do repo i poprawione: przykład MVP z modułu Search i sekcja „Czego tu nie piszemy”
  w PRD 3, data decyzji o mapie (02.12), ciągłość w innych narzędziach (CIAGLOSC.md, ADR-005), nazwy testów
  w skillu, nowe scenariusze testów w protokole.
- `/api/search` zwraca błędy jako `{ "message": … }`, zgodnie z SRS 5.
- Testy hooków: 7/7 zielone (Node 24, Windows); build i testy .NET zielone.

## W toku
- Zmiany czekają na commity Wiktora (agent nie commituje).

## Następny krok
1. Wiktor: 7 commitów i Pull Request `wiktor` → `main` (ten PR ma być zmergowany jako pierwszy).
2. Po zmergowaniu PR-ów całego zespołu: testy 1–9 z `docs/testy/wiktor.md` i wpisanie prawdziwych wyników.

## Decyzje i ustalenia z użytkownikiem
- Hooki ciągłości w Node.js (ADR-005); stan pracy w tym pliku, nie w pamięci narzędzia.
- Bufor po rezerwacji liczony wg spotkania 19.11 (następna rezerwacja od 21:15), nie wg analizy (21:30).
- Commity po angielsku, z prefiksem typu (`feat`, `fix`, `docs`, `test`…), robi je Wiktor ze swojego konta.

## Otwarte pytania / blokery
- Numery decyzji się dublują (004, 005, 008 w paczce PRD/SRS i w paczce AI) – do ustalenia w grupie.
- Bufor 21:15 czy 21:30 oraz horyzont 30 czy 7 dni – do potwierdzenia w grupie.
- `AGENTS.md` (Adrian): sprawdzić, czy §1 każe aktualizować plik stanu, a §6 opisuje zakazy – odwołują się do nich hooki i ADR-005.
