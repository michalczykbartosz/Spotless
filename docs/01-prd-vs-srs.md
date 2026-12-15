# Czym różni się PRD od SRS

## W skrócie

| | **PRD** – Product Requirements Document | **SRS** – Software Requirements Specification |
|---|---|---|
| Odpowiada na pytanie | **Co** budujemy i **po co**? | **Jak** system ma się zachowywać, żeby to osiągnąć? |
| Perspektywa | produktu i biznesu | systemu i jego weryfikacji |
| Główni odbiorcy | właściciel produktu, biznes, cały zespół, interesariusze | programiści, testerzy, architekci, osoba odbierająca system |
| Język | biznesowy, zrozumiały bez wiedzy technicznej | precyzyjny, mierzalny, jednoznaczny |
| Poziom szczegółu | cele, problemy, użytkownicy, zakres | konkretne wymagania z liczbami, regułami i kryteriami |
| Typowa zawartość | problem, wizja, persony, historyjki, KPI, model przychodów, priorytety, ryzyka | wymagania funkcjonalne, reguły, wymagania jakościowe, interfejsy, model danych, ograniczenia |
| Kiedy powstaje | najpierw – decyduje, czy i co budować | potem – na podstawie PRD, przed i w trakcie implementacji |
| Jak sprawdzamy, czy jest dobry | czy cele są mierzalne i uzasadnione | czy każde wymaganie da się przetestować |
| Wzorce | praktyka produktowa (brak jednego standardu) | ISO/IEC/IEEE 29148 (dawniej IEEE 830) |

## Funkcja PRD

PRD jest **umową o celu**. Pozwala zdecydować, czy produkt w ogóle warto budować, i ustala, co będzie uznane za sukces. Jest punktem odniesienia przy każdym sporze o zakres: jeśli funkcja nie przybliża do celu z PRD, nie wchodzi do MVP.

## Funkcja SRS

SRS jest **umową o zachowaniu systemu**. Mówi zespołowi dokładnie, co zbudować, a testerowi – co sprawdzić. Dobre wymaganie w SRS jest jednoznaczne, kompletne, spójne z innymi i weryfikowalne.

## Jak się łączą

Dokumenty tworzą łańcuch **śledzalności**: każde wymaganie w SRS powinno wynikać z celu, historyjki lub ograniczenia w PRD. Wymaganie bez źródła w PRD to sygnał, że albo budujemy coś zbędnego, albo PRD jest niekompletne.

```
PRD: problem → cel SMART → historyjka użytkownika
                                   ↓
SRS:                    wymaganie funkcjonalne → reguła → kryterium akceptacji → test
```

## Przykład ze Spotless – ten sam temat na dwóch poziomach

**W PRD:**
> Kierowca z opłaconą rezerwacją wjeżdża na parking bez domofonu i strażnika. Cel: w ciągu 90 dni od uruchomienia pilotażu ≥ 99% wjazdów z ważną rezerwacją odbywa się automatycznie.

**W SRS:**
> **AC-02.** Kontroler musi porównać odczyt kamery z listą uprawnień i wysłać „otwórz”, gdy tablica jest identyczna, pewność odczytu ≥ 90%, czas mieści się w oknie wjazdu (od 15 min przed początkiem do 15 min przed końcem rezerwacji), a pojazd nie jest już na parkingu. Decyzja w ≤ 2 s (P95), także bez połączenia z chmurą.

PRD nie mówi nic o progu 90% ani o 15 minutach – to szczegóły, które biznesu nie interesują, ale bez nich nie da się zbudować ani przetestować systemu. SRS z kolei nie tłumaczy, *dlaczego* chcemy 99% – to już ustaliło PRD.

## Typowe błędy

- **Technologia w PRD** („użyjemy PostgreSQL”) – to decyzja projektowa, nie wymaganie produktu.
- **Ogólniki w SRS** („system ma być szybki i bezpieczny”) – nie da się ich przetestować; trzeba podać liczby.
- **Brak granic zakresu** – bez listy „poza zakresem” w PRD każdy rozumie produkt inaczej.
- **Powielanie treści** – ta sama informacja w obu dokumentach szybko staje się niespójna; w SRS odwołujemy się do PRD zamiast przepisywać.
