# 001. Podział pracy według etapów procesu

- **Status:** przyjęta
- **Data:** 2026-10-28 (uzupełniona 2026-12-10)
- **Autor:** cały zespół

## Kontekst

Spotless robimy w pięć osób. Każdy musi mieć własną, udokumentowaną część pracy – w kodzie i w dokumentacji – a części nie mogą się dublować.

## Decyzja

Dzielimy produkt na pięć problemów biznesowych leżących na różnych etapach procesu. Każda osoba odpowiada za jeden etap: w analizie, w kodzie (`src/Spotless.Api/Modules/<moduł>`) i w dokumentacji.

| Osoba | Etap procesu | Miara sukcesu | Moduł |
|---|---|---|---|
| Wiktor Kościółek | wyszukanie i rezerwacja miejsca | mediana czasu rezerwacji ≤ 2 min | `Search` |
| Adrian Kida | udostępnienie miejsca prywatnego i koniec najmu | ≥ 98% najmów zakończonych przed powrotem właściciela | `Owners` |
| Oskar Jakubiec | masowe udostępnianie parkingu firmowego | obłożenie weekendowe ≥ 70% | `Companies` |
| Bartosz Michalczyk | fizyczny wjazd i wyjazd przez szlaban | ≥ 99% uprawnionych wjazdów automatycznie | `Access` |
| Mateusz Karpiuk | obsługa wyjątku „miejsce zajęte” | ≥ 90% zgłoszeń zamkniętych w < 10 min | `Support` |

W zadaniu PRD/SRS każdy opracowuje sekcje najbliższe swojemu etapowi (tabela w [README](../README.md)), a części wspólne robimy razem.

## Rozważane alternatywy

- **Podział warstwowy** (frontend / backend / baza) – nierówny wkład i ciągłe zależności między osobami.
- **Podział na dokumenty** (jedna osoba PRD, druga SRS) – kłóci się z wymogiem, by każdy miał własny wkład i przykłady ze swojej części projektu.

## Uzasadnienie

Każdy etap ma inną miarę sukcesu, więc wkład każdej osoby jest rozpoznawalny i mierzalny. Granice między etapami są wyraźne – np. moduł szlabanu zaczyna się, gdy rezerwacja jest opłacona.

## Konsekwencje

- Elementy wspólne (model danych, API, logowanie) wymagają uzgodnień – zapisujemy je w `decyzje/`.
- Zależności między etapami opisujemy jawnie, np. rezerwacja z modułu `Search` jest wejściem dla modułu `Access`.
