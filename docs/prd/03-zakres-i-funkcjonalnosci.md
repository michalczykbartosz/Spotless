# PRD 3. Zakres produktu i kluczowe funkcjonalności

## Co zawiera ta sekcja

- Kluczowe funkcjonalności na poziomie produktu (epiki).
- Historyjki użytkownika: *Jako … chcę …, aby …*.
- Priorytety: co wchodzi do MVP, co później.
- Jawna lista rzeczy **poza zakresem**.

## Dlaczego w PRD

Historyjki opisują **potrzebę**, a nie rozwiązanie: „chcę szybko znaleźć miejsce” zamiast „endpoint z parametrem radius”. Dzięki temu zespół może wybrać najlepsze rozwiązanie, a biznes rozumie, za co płaci. Priorytety MVP to decyzja o wartości biznesowej, więc też należy do PRD. Szczegóły każdej funkcji (liczby, reguły, warunki) przenosimy do SRS.

## 3.1 Kluczowe funkcjonalności

> **Przykład ze Spotless** (ustalenia ze spotkania 28.10):
> 1. **Wyszukiwanie z mapą** – kierowca szuka miejsc przy celu podróży, filtruje po wysokości wjazdu, ładowarce EV, miejscu dla niepełnosprawnych.
> 2. **Rezerwacja i płatność** – BLIK, Apple Pay, Google Pay, cena łączna widoczna od razu.
> 3. **Harmonogram dostępności** – właściciel ustawia, kiedy miejsce jest wolne; firma ustawia regułę „poza godzinami pracy”.
> 4. **Kaucja** – zabezpieczenie właściciela przed przedłużonym postojem.
> 5. **Wjazd bez kontaktu** – rezerwacja staje się uprawnieniem do szlabanu (kamera, aplikacja, PIN).
> 6. **Miejsce zastępcze** – gdy miejsce jest zajęte, kierowca dostaje inne za darmo.
> 7. **Nawigacja ostatniej mili** – instrukcja dojazdu od właściciela („poziom -2, miejsce 45 przy filarze”).

## 3.2 Historyjki użytkownika

> **Przykład ze Spotless:**
>
> | ID | Historyjka | MVP |
> |---|---|---|
> | US-01 | Jako kierowca chcę zobaczyć na mapie wolne miejsca blisko celu na wybrane godziny, aby nie krążyć po okolicy. | tak |
> | US-02 | Jako kierowca chcę widzieć cenę łączną i czas dojścia, aby od razu wybrać najlepsze miejsce. | tak |
> | US-03 | Jako kierowca chcę, żeby miejsce było zablokowane na czas płatności, aby nikt mi go nie zabrał. | tak |
> | US-04 | Jako właściciel chcę ustawić stawkę, kaucję i dni dostępności, aby zarabiać na pustym miejscu. | tak |
> | US-05 | Jako zarządca firmy chcę jednej reguły „udostępniaj po godzinach”, aby nie ustawiać każdego miejsca osobno. | tak |
> | US-06 | Jako kierowca chcę, żeby szlaban otworzył się sam po rozpoznaniu tablicy, aby nie dzwonić domofonem. | tak |
> | US-07 | Jako kierowca chcę zgłosić zajęte miejsce jednym przyciskiem i dostać inne, aby nie tracić czasu. | tak |
> | US-08 | Jako szef ochrony chcę widzieć dzisiejsze rezerwacje i powód odmowy, aby szybko rozwiązać problem przy bramie. | później |
> | US-09 | Jako kierowca chcę zmienić tablicę w trwającej rezerwacji, aby wjechać innym autem. | później |

## 3.3 Priorytetyzacja MVP

MVP = najmniejszy zakres, który pozwala przejść cały proces (znaleźć → zarezerwować → wjechać → wyjechać) i zmierzyć cele z PRD.

> **Przykład ze Spotless** (wyszukiwanie i rezerwacja): każdą funkcję oceniamy w skali 1–21 za korzyść, karę za jej brak, koszt i ryzyko, a wynik to (korzyść + kara) / (koszt + ryzyko).
>
> | Funkcja | Wynik | Decyzja | Dlaczego |
> |---|---|---|---|
> | wyszukiwanie miejsc | 3,23 | MVP | bez niego nie ma procesu |
> | blokada miejsca i płatność | 2,00 | MVP | niski wynik, ale bez płatności proces się nie zamyka |
> | pomiar czasu rezerwacji | 6,00 | MVP | tani, a bez niego nie sprawdzimy celu „mediana ≤ 2 min” |
> | anulowanie ze zwrotem | 2,67 | MVP | najwyżej oceniona funkcja spośród tych, bez których proces by się obył |
> | ponowna rezerwacja jednym dotknięciem | 2,00 | później | w pilotażu będzie mało powracających kierowców |
>
> Sam wynik nie wystarcza: funkcje konieczne do przejścia procesu wchodzą do MVP niezależnie od wyniku, a z pozostałych wybieramy najwyżej ocenione.

## 3.4 Poza zakresem

> **Przykład ze Spotless:**
> - montaż i serwis kamer oraz szlabanów,
> - zabezpieczenia mechaniczne bram (fotokomórki, pętle indukcyjne),
> - import urlopów pracowników (decyzja [005](../decyzje/005-rezygnacja-z-absencji.md)),
> - własny system rozpoznawania tablic – korzystamy z kamer, które już są na parkingach,
> - natywna aplikacja mobilna w pierwszej wersji – najpierw web mobile-first.

Lista „poza zakresem” jest tak samo ważna jak zakres: zapobiega rozrastaniu się projektu i różnym oczekiwaniom interesariuszy.

## Czego tu nie piszemy

Szczegółów działania funkcji: liczb, reguł i warunków, np. promienia 1 km, blokady na 5 minut czy bufora 15 minut. Te trafiają do SRS (wymagania funkcjonalne i reguły biznesowe). Nie piszemy też, jak funkcja będzie zbudowana – endpointy i model danych opisuje SRS 5.
