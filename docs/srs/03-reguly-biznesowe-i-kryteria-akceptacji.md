# SRS 3. Reguły biznesowe i kryteria akceptacji

## Co zawiera ta sekcja

1. **Reguły biznesowe** – warunki i ograniczenia, których system musi pilnować niezależnie od tego, która funkcja z nich korzysta (np. „wjazd tylko w oknie czasowym rezerwacji”).
2. **Kryteria akceptacji** – konkretne scenariusze w formacie *Mając – gdy – wtedy* (Given–When–Then), na podstawie których tester i klient odbierają funkcję.

## Dlaczego w SRS

Reguły biznesowe mają postać biznesową, ale w PRD wystarczy cel („wpuszczamy tylko osoby z rezerwacją”). Do implementacji potrzebne są dokładne liczby, granice i wyjątki – a te zmieniają zachowanie systemu, więc należą do specyfikacji. Kryteria akceptacji w SRS zamieniają wymaganie w test: jeśli scenariusz przechodzi, wymaganie jest spełnione.

Rozdzielamy reguły od wymagań funkcjonalnych, bo jedna reguła dotyczy kilku funkcji. Przykład: okno wjazdu (RB-AC-01) obowiązuje przy odczycie kamery, PIN-ie i przycisku w aplikacji.

## Format reguły

`RB-<moduł>-NN` · treść · przykład liczbowy · które wymagania z niej korzystają.

## Przykład ze Spotless – reguły modułu szlabanu

| ID | Reguła | Przykład | Wymagania |
|---|---|---|---|
| RB-AC-01 | **Okno wjazdu:** od 15 min przed początkiem do 15 min przed końcem rezerwacji, granice włącznie. | rezerwacja 17:00–21:00 → wjazd 16:45–20:45 | AC-02, AC-03, AC-05 |
| RB-AC-02 | **Jeden wjazd naraz:** kolejny wjazd na to samo uprawnienie dopiero po wyjeździe. | auto na parkingu → drugi wjazd odrzucony | AC-02, AC-03, AC-05 |
| RB-AC-03 | **Wyjazd zawsze dozwolony**, także po końcu lub anulowaniu rezerwacji. Przekroczenie czasu rozlicza moduł kaucji. | wyjazd o 23:00 przy rezerwacji do 21:00 → otwiera | AC-02 |
| RB-AC-04 | **Próg pewności:** LPR otwiera tylko przy identycznej tablicy i pewności odczytu ≥ 90%. Brak dopasowania „rozmytego”. | WE4K724 przy uprawnieniu WE4K721 → odmowa | AC-02 |
| RB-AC-05 | **Otwarcie z aplikacji:** tylko aktywne uprawnienie, w oknie wjazdu, telefon ≤ 50 m od bramy, raz na wjazd. | telefon 600 m od bramy → odmowa z odległością | AC-03 |
| RB-AC-06 | **Odwołanie:** anulowanie lub wygaśnięcie rezerwacji odwołuje uprawnienie w ≤ 60 s; nie blokuje wyjazdu. | anulowanie 17:30 → do 17:31 status „odwołane” | AC-01 |

Przykłady reguł z innych modułów: cena = stawka × czas + 2 zł opłaty serwisowej (np. 8 zł/h × 4 h + 2 zł = 34 zł); rezerwacja w pełnych kwadransach, od 30 min do 24 h; zgłoszenie „miejsce zajęte” tylko z odległości ≤ 100 m; maks. 2 automatycznie obsłużone zgłoszenia w 30 dni.

## Przykład ze Spotless – kryteria akceptacji

Dane wspólne: rezerwacja R-1024, tablica **WE 4K721**, brama „Brama Północna – wjazd”, piątek 17:00–21:00 (okno wjazdu 16:45–20:45), próg pewności 90%.

| # | Mając | Gdy | Wtedy |
|---|---|---|---|
| 1 | aktywne uprawnienie, auto poza parkingiem | kamera o 16:50 odczyta „WE4K721” z pewnością 96% | szlaban otwiera się w ≤ 2 s, auto ma status „na parkingu”, w dzienniku jest wpis LPR |
| 2 | te same dane | odczyt nastąpi o 16:44 | szlaban zostaje zamknięty, kierowca widzi „Wjazd możliwy od 16:45”; ten sam odczyt o 16:45 otwiera |
| 3 | te same dane | kamera o 17:10 odczyta „WE4K72I” z pewnością 78% | odmowa z powodem „niska pewność”, kierowca w ≤ 5 s dostaje przycisk otwarcia |
| 4 | uprawnienie WE 4K721 | podjedzie auto WE 4K724 (pewność 99%) | odmowa – brak uprawnienia (0 otwarć w 200 próbach z podobnymi tablicami) |
| 5 | auto poza parkingiem | kierowca anuluje rezerwację o 17:30:00 | do 17:31:00 uprawnienie jest odwołane, odczyt o 17:32 kończy się odmową |
| 6 | odmowa LPR o 17:10, telefon 20 m od bramy | kierowca naciśnie „Otwórz szlaban” | szlaban otwiera się w ≤ 3 s, w dzienniku wpis APP; drugie naciśnięcie po wjeździe jest odrzucone |

> **Przykład ze Spotless – od kryterium do testu:** scenariusze 1–5 są zapisane jako testy automatyczne (`tests/Spotless.Api.Tests/GateDecisionRulesTests.cs`), np. `Denies_one_minute_before_window_and_says_when_entry_is_possible` dla scenariusza 2. Kryterium z SRS jest więc dosłownie wykonywalne.

## Dobre praktyki

- Każde kryterium ma **konkretne dane** (godziny, tablice, procenty), a nie „w odpowiednim czasie”.
- Do każdej reguły piszemy przypadek **graniczny** (16:44 / 16:45, pewność 89% / 90%) – na granicach najczęściej są błędy.
- Scenariusz negatywny (odmowa) jest tak samo ważny jak pozytywny.
