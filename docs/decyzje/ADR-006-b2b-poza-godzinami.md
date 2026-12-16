# ADR-006: Parking firmowy (B2B) wynajmowany tylko poza godzinami pracy firmy

- Status: przyjęta
- Data: 2026-12-13
- Autor: Oskar

## Kontekst
W analizach pojawiły się dwa warianty modułu firmowego: (a) monetyzacja parkingu firmowego dla kierowców
z miasta, gdy firma nie pracuje, oraz (b) wewnętrzna pula miejsc pracowników (urlopy, zwolnienia miejsc,
przydział rotacyjny w dni robocze). Wariant (b) to inny produkt i inny klient niż reszta Spotless.

## Decyzja
Moduł Companies realizuje **wyłącznie wariant (a)**: firma ustawia godziny i dni pracy, stawkę oraz bufory,
a system sam udostępnia jej miejsca **poza godzinami pracy** (wieczory, noce, dni wolne, weekendy) jako okna
dostępności (`AvailabilitySource.CompanyRule`). Nie obsługujemy zwalniania miejsc przez pracowników, urlopów,
puli rotacyjnej ani przydziału miejsc w godzinach pracy.

## Rozważane alternatywy
- Wariant (b) z analizy indywidualnej – odrzucony: nie wnosi podaży dla kierowców Spotless, wymaga importu
  danych kadrowych (RODO) i dubluje rolę systemów rezerwacji biurek.

## Konsekwencje
- Miara sukcesu Osoby 3: obłożenie parkingu firmowego poza godzinami pracy (weekendy) ≥ 70%.
- Agent nie dodaje funkcji „pracowniczych” do Companies. Pole `Spot.AssignedEmployeeId` i typ rezerwacji
  `EmployeeAssignment` w modelu nie są rozwijane w MVP.
- Bufor przed rozpoczęciem pracy (domyślnie 60 min) chroni firmę przed autem kierowcy rano.
