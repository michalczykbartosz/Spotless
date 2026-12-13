# PRD 4. Metryki sukcesu

## Co zawiera ta sekcja

Miary, po których poznamy, że produkt odniósł sukces: dla każdej – definicja, wartość docelowa, wartość wyjściowa, termin i źródło danych. Dodatkowo miary równoważące, które chronią przed „oszukiwaniem” głównej metryki.

## Dlaczego w PRD

Metryki sukcesu definiują, *po co* budujemy produkt, i pozwalają podjąć decyzję biznesową (rozwijać / zmienić / zamknąć). SRS opisuje tylko, jak system ma zbierać dane do pomiaru – sama wartość docelowa i jej znaczenie należą do PRD.

## Przykład ze Spotless – miary etapów procesu

| Etap | Miara | Cel | Kto odpowiada |
|---|---|---|---|
| wyszukanie i rezerwacja | mediana czasu od otwarcia aplikacji do opłaconej rezerwacji | ≤ 2 min | Wiktor |
| najem prywatny | odsetek najmów zakończonych przed powrotem właściciela | ≥ 98% | Adrian |
| parking firmowy | obłożenie weekendowe miejsc udostępnionych regułą | ≥ 70% | Oskar |
| wjazd przez szlaban | udział automatycznych wjazdów (LPR, aplikacja, PIN) | ≥ 99% | Bartosz |
| wyjątek „miejsce zajęte” | odsetek zgłoszeń zamkniętych w < 10 min bez konsultanta | ≥ 90% | Mateusz |

## Przykład ze Spotless – pełna karta jednej metryki

> **KPI-1: Udział automatycznych wjazdów (UAW)**
> - **Definicja:** wjazdy z ważnym uprawnieniem otwarte przez kamerę, aplikację lub PIN ÷ wszystkie wjazdy z ważnym uprawnieniem (łącznie z przyciskiem strażnika i otwarciem przez operatora).
> - **Cel:** ≥ 99%.
> - **Wartość wyjściowa:** ok. 0% – tablic gości nie ma dziś na liście kamery; zmierzymy ją przez 2 tygodnie przed startem.
> - **Termin:** dni 61–90 od uruchomienia pilotażu (bez okresu rozruchu).
> - **Źródło danych:** dziennik zdarzeń wjazdu, raport tygodniowy.
> - **Miara równoważąca:** nieuprawnione otwarcia ≤ 0,1% – najprostszy sposób na 99% to wpuszczać wszystkich.

## Zasady dobrej metryki

- Ma **wartość wyjściową** – bez niej nie wiadomo, czy jest poprawa.
- Ma **termin** i **źródło danych** – inaczej nikt jej nie zmierzy.
- Mierzy **efekt dla użytkownika** (czas, odsetek), a nie aktywność zespołu (liczba funkcji).
- Ma **miarę równoważącą**, jeśli łatwo ją „podkręcić” kosztem jakości.
