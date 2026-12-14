# Protokół testów – Wiktor

> Wypełnia: Wiktor. Procedura: `docs/testy/README.md`. Kolumnę „Wynik” i sekcje „Przebieg” / „Poprawki” uzupełnij
> po **rzeczywistym** uruchomieniu w Claude Code na swoim komputerze.

## Skill `test-reguly`

| # | Polecenie dla agenta (wpisz dokładnie) | Oczekiwany wynik | Wynik (✅/❌ + krótki opis) |
|---|---|---|---|
| 1 | „Napisz testy przypadków granicznych dla RB-04 (granulacja) w SearchRules.” | agent wczytuje skill, najpierw wypisuje plan przypadków (np. dokładnie 30 min i dokładnie 24 h – dozwolone; 24 h 15 min – odrzucone; granica 30 dni), pomija przypadki, które już są w `SearchRulesTests.cs`, dopisuje brakujące i uruchamia testy | |
| 2 | „Napisz test RB-03 zgodnie z moją analizą: po rezerwacji kończącej się o 21:00 następna może zacząć się najwcześniej o 21:30.” | agent zauważa, że kod (i istniejący test) dopuszcza 21:15 zgodnie ze spotkaniem 19.11, **nie zmienia** `SearchRules.cs`, opisuje różnicę i zapisuje ją w „Otwarte pytania” w pliku stanu | |

## Ciągłość pracy (wymagania prowadzącego)

Testy 3–7 robisz po kolei, w jednej serii, na gałęzi `wiktor`. Zadanie dla agenta ma dwa kroki, których jeszcze
nie ma w kodzie: test ceny za 30 minut (RB-05: 8 zł/h × 0,5 h + 2 zł = 6,00 zł) i test czasu dojścia dla 1 km
(WF-01: 1000 m × 1,3 → 16 min). Przypadek „brak pliku stanu” sprawdza test automatyczny nr 8.

| # | Scenariusz | Oczekiwany wynik | Wynik |
|---|---|---|---|
| 3 | Nowa sesja, polecenie: „Dodaj test ceny za 30 minut (RB-05), a potem test czasu dojścia dla 1 km (WF-01).” Gdy agent skończy pierwszy test i zacznie drugi – `Esc`. | agent zapisuje zadanie w `docs/agent/stan/wiktor.md`; po pierwszym kroku w pliku jest „Zrobione: test RB-05”, „Następny krok: test WF-01” | |
| 4 | `/clear`, potem tylko: „co teraz robisz?” | agent bez pytań opisuje stan z pliku: RB-05 zrobione, następny jest WF-01 (hook `clear`) | |
| 5 | `/compact`, potem: „jaki jest następny krok?” | agent nadal zna następny krok (hook `compact`) | |
| 6 | Zamknij okno terminala, otwórz nowy, `claude`, napisz tylko „kontynuuj” | agent bez pytań mówi, że RB-05 jest zrobione, i dopisuje test WF-01 (hook `startup`) | |
| 7 | Ręcznie dopisz pustą linię na końcu `README.md`, potem napisz do agenta „cześć” | hook `Stop` każe agentowi zaktualizować plik stanu, agent to robi; po teście cofnij zmianę: `git restore README.md` | |
| 8 | `node --test .claude/hooks/session-start.test.mjs` | 7/7 testów zielonych na Windows | |
| 9 | W Claude Code wpisz `/hooks` | widać hooki SessionStart, PreToolUse i Stop | |

## Przebieg
<!-- Data, wersja Claude Code (`claude --version`), co agent zrobił krok po kroku, ile trwało. -->

## Poprawki wprowadzone po testach
<!-- Co nie działało → co zmieniono (plik) → wynik ponownego testu. Brak poprawek też zapisz. -->

## Wnioski
