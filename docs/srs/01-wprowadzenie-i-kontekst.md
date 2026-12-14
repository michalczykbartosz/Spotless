# SRS 1. Wprowadzenie i kontekst systemu

## Co zawiera ta sekcja

- **Cel dokumentu i odbiorcy.**
- **Zakres systemu** – co system robi, w jednym akapicie, z odwołaniem do PRD.
- **Słownik pojęć** – dokładne definicje terminów używanych w wymaganiach.
- **Aktorzy i role** – kto korzysta z systemu i co może.
- **Kontekst** – systemy zewnętrzne, z którymi system się komunikuje.

## Dlaczego w SRS

Wymagania są jednoznaczne tylko wtedy, gdy wszyscy tak samo rozumieją pojęcia. „Rezerwacja”, „uprawnienie” czy „bufor” mogą znaczyć co innego dla programisty, testera i klienta. Słownik i lista aktorów są punktem odniesienia dla całej reszty SRS. W PRD wystarczają nazwy grup użytkowników i persony – SRS potrzebuje dokładnych ról z uprawnieniami.

## 1.1 Cel dokumentu

> **Przykład ze Spotless:** Dokument opisuje wymagania wobec systemu Spotless (API i aplikacji webowej) dla zespołu programistów i testerów. Uzasadnienie biznesowe i cele są w PRD; tutaj do nich odwołujemy się zamiast powtarzać.

## 1.2 Słownik pojęć

> **Przykład ze Spotless:**
>
> | Pojęcie | Definicja |
> |---|---|
> | **Miejsce parkingowe** | element z unikalnym identyfikatorem, lokalizacją (adres, numer, piętro), właścicielem i harmonogramem dostępności powiązanym ze stawką godzinową |
> | **Okno dostępności** | przedział czasu, w którym miejsce jest wolne albo zablokowane; źródło: właściciel lub reguła firmowa |
> | **Bufor** | czas między końcem rezerwacji a powrotem właściciela (15, 30 lub 45 min), w którym miejsca nie można wynająć |
> | **Kaucja** | kwota blokowana na karcie kierowcy (50–200 zł), z której pobiera się karę za przedłużony postój |
> | **Pula awaryjna** | miejsca trzymane wyłącznie na miejsca zastępcze |
> | **Punkt dostępu** | jeden przejazd z kamerą i szlabanem, np. „Brama Północna – wjazd” |
> | **Uprawnienie wjazdu** | rekord z rezerwacji: tablica, parking, okno wjazdu, status |
> | **Okno wjazdu** | od 15 min przed początkiem do 15 min przed końcem rezerwacji |
> | **Pewność odczytu** | wartość 0–100% zwracana przez kamerę razem z numerem tablicy |

## 1.3 Aktorzy i role

> **Przykład ze Spotless** (ustalenia ze spotkania 19.11):
>
> | Rola | Uprawnienia |
> |---|---|
> | Kierowca | wyszukiwanie, rezerwacja, płatność, check-in i check-out, zgłoszenie „miejsce zajęte” |
> | Właściciel prywatny | tylko własne miejsca: kalendarz, stawka, kaucja, zgłoszenie szkody |
> | Zarządca parkingu B2B | tylko własny parking: godziny udostępniania, miejsca, stawki, raporty |
> | Ochrona | dzisiejsze uprawnienia i odmowy, ręczne otwarcie szlabanu z powodem |
> | Konsultant | zgłoszenia i decyzje w sprawach spornych |
> | Administrator | konfiguracja systemu, konta i role |
>
> Serwer sprawdza nie tylko rolę, ale też to, czy zasób należy do użytkownika – nikt nie otworzy cudzej rezerwacji, nawet znając jej numer.

## 1.4 Kontekst systemu

> **Przykład ze Spotless:**
>
> ```
> Kierowca / Właściciel / Zarządca ──► aplikacja web (mobile-first) ──► Spotless API ──► PostgreSQL + PostGIS
>                                                                          │
>          OpenFreeMap, GUGiK ◄─────────────────────────────────────────┤
>          operator płatności ◄─────────────────────────────────────────┤
>          kontroler bramy (kamera LPR + sterownik szlabanu) ◄──────────┘
> ```
>
> Szczegóły interfejsów: [05-interfejsy-i-dane](05-interfejsy-i-dane.md).

## 1.5 Założenia i zależności techniczne

> **Przykład ze Spotless:** kierowca ma telefon z internetem i GPS; parkingi pilotażowe mają kamery LPR, które potrafią same sterować szlabanem na podstawie listy tablic; płatności obsługuje zewnętrzny licencjonowany operator.
