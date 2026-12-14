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

- 7 commitów Wiktora i PR `wiktor` → `main` – zmergowany.

- Test 8: ✅ 7/7 testów hooków (Node 24, Windows), uruchomione przez agenta w Claude Code.
- Test 9: ✅ `/hooks` pokazuje [Project] PreToolUse (`guard.mjs`), SessionStart (`session-start.mjs`,
  startup/resume/clear/compact) i Stop (`stop-check.mjs`); Claude Code 2.1.332.
- Test 3 w protokole zmieniony: agent sam czeka po kroku RB-05 na „dalej” (zamiast `Esc`, który zależał od refleksu).
- Test 1 (RB-04 granulacja): agent wypisał plan 10 przypadków, po „dalej” dopisał do `SearchRulesTests.cs`
  3 wiersze `Validates_interval` + 5 testów (30 min, 24 h / 24 h 15 min, koniec = początek, koniec 21:10,
  start 17:00:01, start = najbliższy kwadrans / 1 s w przeszłości, horyzont ze stałej, `NextQuarter(16:45:01)`).
  `SearchRulesTests` 28/28, cały `dotnet test` 108/108 zielone. Niezacommitowane.
- Zrobione: test RB-05 (test 3 z protokołu) – `Price_for_30_minutes_is_half_rate_plus_service_fee`
  (8 zł/h × 0,5 h + 2 zł = 6,00 zł). `SearchRulesTests` 29/29, cały `dotnet test` 109/109 zielone. Niezacommitowane.
- Zrobione (test 6 protokołu, nowa sesja + „kontynuuj”): test WF-01 – `Walk_time_for_1_km_is_16_minutes`
  (1000 m × 1,3 = 1300 m przy 5 km/h = 15,6 → 16 min). Cały `dotnet test` 110/110 zielone. Niezacommitowane.
- Test 7: ✅ po ręcznej zmianie `README.md` i „cześć” hook `Stop` zablokował koniec odpowiedzi i kazał
  zaktualizować plik stanu – agent to zrobił. Zmiana w `README.md` cofnięta (`git restore`).
- Uwaga do „Wniosków”: `guard.mjs` blokuje też odczyt pamięci Claude Code (`~/.claude/projects/...`), bo leży poza repo.
- Protokół `docs/testy/wiktor.md` wypełniony: wyniki 1–9 (wszystkie ✅), Przebieg, Poprawki, Wnioski.
  `dotnet test` 110/110, testy hooków 7/7. Niezacommitowane.

## W toku
- Czekamy na PR-y Mateusza (gałęzie `mateusz` i `docs-prd-srs-mateusz`, bez konfliktów), Adriana i Oskara.

## Następny krok
1. Wiktor: commity `test(search): …` i `docs(agent): …`, push, PR `wiktor` → `main`.
2. Potem: próba demo (testy 3, 4, 6), usunięcie `_paczki/`, ZIP i PDF grupy.

## Decyzje i ustalenia z użytkownikiem
- Hooki ciągłości w Node.js (ADR-005); stan pracy w tym pliku, nie w pamięci narzędzia.
- Bufor po rezerwacji liczony wg spotkania 19.11 (następna rezerwacja od 21:15), nie wg analizy (21:30).
- Commity po angielsku, z prefiksem typu (`feat`, `fix`, `docs`, `test`…), robi je Wiktor ze swojego konta.

## Otwarte pytania / blokery
- Numery decyzji się dublują (004, 005, 008 w paczce PRD/SRS i w paczce AI) – do ustalenia w grupie.
- Bufor 21:15 czy 21:30 oraz horyzont 30 czy 7 dni – do potwierdzenia w grupie.
  14.12: prośba o test RB-03 wg analizy (najwcześniej 21:30) – wstrzymana. Kod i test `Next_reservation_starts_after_buffer`
  dopuszczają 21:15 (19.11). Test „21:15 → zajęte” byłby czerwony bez zmiany `IsFree`.
- RB-04 a zmiana czasu: „24 h” liczone w czasie rzeczywistym (UTC), w noc zmiany na zegarze 23/25 h – bez testu, do ustalenia.
- Protokoły (`docs/testy/wiktor.md`, `bartosz.md`) odsyłają do `docs/testy/README.md`, którego nie ma w repo –
  pewnie w paczce Adriana; do dopilnowania w grupie.
- `AGENTS.md` (Adrian): sprawdzić, czy §1 każe aktualizować plik stanu, a §6 opisuje zakazy – odwołują się do nich hooki i ADR-005.
