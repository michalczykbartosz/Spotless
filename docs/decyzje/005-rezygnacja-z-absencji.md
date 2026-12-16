# 005. Rezygnacja z importu urlopów (tabela ABSENCJA)

- **Status:** przyjęta
- **Data:** 2026-12-07
- **Autor:** Oskar Jakubiec

## Kontekst

W schemacie bazy z 04.11 była tabela ABSENCJA i endpoint `POST /companies/{id}/absences/import`: firma importuje urlopy pracowników, a ich stałe miejsca wracają do puli na czas nieobecności. Przy rozpoczęciu implementacji okazało się, że to osobny, duży temat (formaty plików kadrowych, dane osobowe pracowników, przydział miejsc pracownikom).

## Decyzja

Rezygnujemy z importu urlopów w obecnym zakresie. Parking firmowy udostępniamy regułą „poza godzinami pracy” (dni robocze po zamknięciu firmy, weekendy), z buforem przed powrotem pracowników.

## Rozważane alternatywy

- **Import z pliku CSV/Excel** – dużo pracy przy walidacji formatów, dane kadrowe to dane wrażliwe (RODO).
- **Integracja z systemem kadrowym** – poza możliwościami projektu semestralnego.
- **Ręczne zgłaszanie nieobecności w aplikacji** – sensowne, ale wymaga modułu pracowników, którego nie mamy w MVP.

## Uzasadnienie

Reguła godzinowa daje większość wartości (wieczory i weekendy to największa pula wolnych miejsc firmowych) przy ułamku kosztu. Zmniejszamy też zakres przetwarzanych danych osobowych.

## Konsekwencje

- Tabela `Absence` i wartość `AbsenceImport` zostały usunięte z modelu danych.
- Na Confluence trzeba usunąć endpoint importu i tabelę ABSENCJA, żeby dokumentacja zgadzała się z kodem.
- Funkcję można wrócić do backlogu po MVP.
