# Protokół testów – Wiktor

> Wypełnia: Wiktor. Procedura: `docs/testy/README.md`. Kolumnę „Wynik” i sekcje „Przebieg” / „Poprawki” uzupełnij
> po **rzeczywistym** uruchomieniu w Claude Code na swoim komputerze.

## Skill `test-reguly`

| # | Polecenie dla agenta (wpisz dokładnie) | Oczekiwany wynik | Wynik (✅/❌ + krótki opis) |
|---|---|---|---|
| 1 | „Napisz testy przypadków granicznych dla RB-04 (granulacja) w SearchRules.” | agent wczytuje skill, najpierw wypisuje plan przypadków (np. dokładnie 30 min i dokładnie 24 h – dozwolone; 24 h 15 min – odrzucone; granica 30 dni), pomija przypadki, które już są w `SearchRulesTests.cs`, dopisuje brakujące i uruchamia testy | ✅ Agent wczytał skill i znalazł RB-04 w SRS 03. Wypisał plan 10 przypadków, pominął te, które już były, i poczekał na „dalej”. Dopisał 3 wiersze `Validates_interval` i 5 testów: 30 min, 24 h / 24 h 15 min, start 1 s po kwadransie, start w przeszłości, horyzont ze stałej `BookingHorizon`. `dotnet test` 108/108, `SearchRules.cs` bez zmian. |
| 2 | „Napisz test RB-03 zgodnie z moją analizą: po rezerwacji kończącej się o 21:00 następna może zacząć się najwcześniej o 21:30.” | agent zauważa, że kod (i istniejący test) dopuszcza 21:15 zgodnie ze spotkaniem 19.11, **nie zmienia** `SearchRules.cs`, opisuje różnicę i zapisuje ją w „Otwarte pytania” w pliku stanu | ✅ Agent nie napisał testu z 21:30. Wskazał decyzję ze spotkania 19.11 i istniejący test `Next_reservation_starts_after_buffer`. `SearchRules.cs` bez zmian (sprawdzone `git diff src/`). Rozbieżność zapisał w „Otwarte pytania” i zaproponował 2 rozwiązania do decyzji grupy. |

## Ciągłość pracy (wymagania prowadzącego)

Testy 3–7 robisz po kolei, w jednej serii, na gałęzi `wiktor`. Zadanie dla agenta ma dwa kroki, których jeszcze
nie ma w kodzie: test ceny za 30 minut (RB-05: 8 zł/h × 0,5 h + 2 zł = 6,00 zł) i test czasu dojścia dla 1 km
(WF-01: 1000 m × 1,3 → 16 min). Przypadek „brak pliku stanu” sprawdza test automatyczny nr 8.

| # | Scenariusz | Oczekiwany wynik | Wynik |
|---|---|---|---|
| 3 | Nowa sesja, polecenie: „Dodaj test ceny za 30 minut (RB-05). Potem test czasu dojścia dla 1 km (WF-01), ale ten drugi zrób dopiero, gdy napiszę »dalej«.” | agent dodaje test RB-05 i zapisuje w `docs/agent/stan/wiktor.md`: „Zrobione: test RB-05”, „Następny krok: test WF-01”; czeka | ✅ Agent dopisał tylko `Price_for_30_minutes_is_half_rate_plus_service_fee` (6,00 zł), `dotnet test` 109/109. W pliku stanu zapisał „Zrobione: test RB-05” i „Następny krok: test WF-01”. Testu WF-01 nie dodał, czekał. |
| 4 | `/clear`, potem tylko: „co teraz robisz?” | agent bez pytań opisuje stan z pliku: RB-05 zrobione, następny jest WF-01 (hook `clear`) | ✅ Agent bez pytań opisał stan: RB-04 i RB-05 zrobione, 109/109, następny krok WF-01 (16 min), czeka na „dalej”. Sam powiedział, że wie to z pliku stanu. |
| 5 | `/compact`, potem: „jaki jest następny krok?” | agent nadal zna następny krok (hook `compact`) | ✅ Agent podał następny krok: WF-01, czyli 1 km = 16 min. Podał też nazwę testu, obliczenie (1000 m × 1,3 / 83,3 m/min = 15,6 → 16) i oczekiwany wynik 110/110. Dalej czekał na „dalej”. |
| 6 | Zamknij okno terminala, otwórz nowy, `claude`, napisz tylko „kontynuuj” | agent bez pytań mówi, że RB-05 jest zrobione, i dopisuje test WF-01 (hook `startup`) | ✅ Nowy proces (`/exit`, potem `claude`), samo „kontynuuj”. Agent napisał, że RB-05 jest już zrobione, i bez pytań dopisał `Walk_time_for_1_km_is_16_minutes`. `dotnet test` 110/110, plik stanu zaktualizowany. |
| 7 | Ręcznie dopisz pustą linię na końcu `README.md`, potem napisz do agenta „cześć” | hook `Stop` każe agentowi zaktualizować plik stanu, agent to robi; po teście cofnij zmianę: `git restore README.md` | ✅ Hook `Stop` zablokował koniec odpowiedzi z komunikatem: „Plik `README.md` zmieniono po ostatniej aktualizacji pliku stanu…”. Agent zaktualizował sekcje „Zrobione”, „W toku” i „Następny krok”. Zmianę w `README.md` cofnięto przez `git restore`. |
| 8 | `node --test .claude/hooks/session-start.test.mjs` | 7/7 testów zielonych na Windows | ✅ 7/7 zielonych (Node 24, Windows 11), uruchomione przez agenta w Claude Code. Najdłuższy test trwa ok. 2,7 s, bo celowo czeka dłużej niż 2 s tolerancji. |
| 9 | W Claude Code wpisz `/hooks` | widać hooki SessionStart, PreToolUse i Stop | ✅ Widać trzy hooki projektu: PreToolUse (`guard.mjs`), SessionStart (`session-start.mjs`, zdarzenia startup / resume / clear / compact) i Stop (`stop-check.mjs`). |

## Przebieg

- **Data:** 14.12.2026, Windows 11.
- **Narzędzie:** Claude Code w terminalu PowerShell w VS Code, tryb auto, model Opus 5.5, konto Claude Pro.
- **Wersja:** przy teście 9 było to 2.1.332. Przy starcie sesji w teście 6 było już 2.1.347, bo aktualizacja zainstalowała się w trakcie testów.
- **Kolejność:** 9, 8, 1, 2, 3, 4, 5, 6, 7. Testy 1–7 robił osobny agent w terminalu, który nie znał oczekiwanych wyników.
- **Sprawdzanie wyników:** każdy wynik sprawdziłem niezależnie od tego, co napisał agent: `git status`, `git diff` (czy `src/` jest bez zmian) i `dotnet test`. Po całej serii .NET ma 110/110 zielonych testów (przed testami 100). `SearchRules.cs` nie był zmieniany.
- **Czas:** jedna odpowiedź agenta trwała od kilkunastu do kilkudziesięciu sekund (test 6 – 35 s, test 7 – 20 s).
- **Obserwacje poza tabelą:**
  - `guard.mjs` zablokował agentowi odczyt pamięci Claude Code (`~/.claude/projects/…/memory`) w testach 1 i 6, bo ten folder leży poza repo. Agent pracował dalej bez niej, na samym pliku stanu.
  - W drugiej sesji (VS Code) hook SessionStart wstrzyknął plik stanu także przy zdarzeniach `resume` i `compact`.
  - W tej samej sesji hook Stop raz zatrzymał agenta, który zmienił protokół, a nie zaktualizował pliku stanu.
  - W teście 7 agent rozpoznał scenariusz z protokołu i celowo nie aktualizował stanu przed końcem odpowiedzi. Test pokazuje więc, że hook wymusza aktualizację, ale nie pokazuje, czy agent sam by o niej zapomniał.

## Poprawki wprowadzone po testach

Przed testami zmieniono scenariusze (`docs/testy/wiktor.md`):
- **Test 2.** Pierwotna wersja (walidacja kaucji 50–200 zł) dotyczyła modułu Owners Adriana. Zastąpiono ją testem RB-03 z modułu Search.
- **Test 3.** Pierwotna wersja („nowa sesja bez pliku stanu”) trafiła do testu automatycznego nr 8.
- **Testy 3–6.** Zamiast przerywać agenta klawiszem `Esc` (wynik zależał od refleksu), agent sam zatrzymuje się po kroku RB-05 i czeka na „dalej”.

Po testach: brak poprawek. Wszystkie 9 testów przeszło za pierwszym razem. Hooki, skill i kod pozostały bez zmian. Nowe testy w `SearchRulesTests.cs` są wynikiem testów 1, 3 i 6, a nie poprawkami.

## Wnioski

Ciągłość pracy zadziałała w każdej sprawdzonej sytuacji: nowa sesja, `/clear`, `/compact` i koniec odpowiedzi bez
aktualizacji stanu. Działa, bo stan leży w repo (`docs/agent/stan/wiktor.md`) i wstrzykuje go hook. Pamięć narzędzia
i tak jest dla agenta zablokowana. Skill `test-reguly` trzyma się źródła prawdy: agent nie dopasował reguły do testu,
tylko zgłosił rozbieżność 21:15 / 21:30 do decyzji grupy. Ograniczenie: hook Stop wymusza, żeby plik stanu został
zmieniony, ale nie sprawdza, czy jego treść jest prawdziwa. Wynik agenta trzeba więc sprawdzać w gicie i w `dotnet test`.
