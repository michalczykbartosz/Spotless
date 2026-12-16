# PRD 5. Założenia, ryzyka, harmonogram i otwarte pytania

## Co zawiera ta sekcja

- **Założenia** – rzeczy, które przyjmujemy za prawdziwe, ale jeszcze ich nie sprawdziliśmy.
- **Ryzyka** – co może sprawić, że cel nie zostanie osiągnięty, i co wtedy robimy.
- **Harmonogram** – kamienie milowe na poziomie produktu.
- **Otwarte pytania** – decyzje, które trzeba jeszcze podjąć.

## Dlaczego w PRD

Decyzja „budujemy” opiera się na założeniach biznesowych. Jeśli założenie okaże się fałszywe, trzeba zmienić produkt, a nie tylko kod. Harmonogram na poziomie kamieni milowych interesuje interesariuszy; szczegółowy plan zadań to już narzędzie zespołu (tablica zadań), a nie wymaganie.

## 5.1 Założenia

| ID | Założenie | Jak sprawdzimy | Co, jeśli fałszywe |
|---|---|---|---|
| Z-1 | Kamery na parkingach pilotażowych poprawnie odczytują ≥ 95% tablic | 2 tygodnie odczytów, ręczne porównanie 300 przejazdów | przy 88% cel 99% automatycznych wjazdów jest nieosiągalny – potrzebny inny kanał zapasowy |
| Z-2 | Kierowca przy bramie ma internet i lokalizację z dokładnością ≤ 50 m | pomiary na ulicy, w garażu podziemnym i na osiedlu | otwarcie z aplikacji zastępujemy kodem PIN/QR |
| Z-3 | Firmy zgodzą się udostępniać parking po godzinach za prowizję | rozmowy z 2–3 zarządcami | zmieniamy model na abonament |
| Z-4 | Właściciele prywatni zaakceptują kaucję 50–200 zł jako wystarczające zabezpieczenie | ankieta wśród właścicieli | wyższa kaucja lub ubezpieczenie |

## 5.2 Ryzyka

> **Przykład ze Spotless:**
>
> | Ryzyko | Wpływ | Reakcja |
> |---|---|---|
> | Za mała podaż miejsc na starcie (pusty rynek) | kierowcy nie znajdują miejsc i odchodzą | start od parkingów B2B, które dają dużo miejsc naraz |
> | Darmowa usługa map (OpenFreeMap) zostanie wyłączona | aplikacja bez mapy | adres stylu mapy w konfiguracji – zmiana dostawcy bez zmian w kodzie |
> | Nadużycia zgłoszeń „miejsce zajęte” | koszty darmowych miejsc zastępczych | zdjęcie z aparatu, limit 2 zgłoszeń na 30 dni |
> | Różny sprzęt szlabanów u klientów | wolne wdrożenia | w pilotażu jeden typ kamery + przekaźnik |

## 5.3 Harmonogram (kamienie milowe)

> **Przykład ze Spotless:**
>
> | Termin | Kamień milowy |
> |---|---|
> | 28.10 | definicja miejsca parkingowego, główne funkcjonalności, wizualizacje widoków |
> | 04.11 | model płatności i przychodów, schemat bazy, kluczowe endpointy API |
> | 19.11 | mapy i lokalizacja, logowanie i bezpieczeństwo, ustawienia |
> | 02.12 | wybór narzędzi, baza danych, start implementacji |
> | grudzień | MVP modułów: wyszukiwanie, właściciel, B2B, szlaban, zgłoszenia |
> | pilotaż | 2–3 parkingi, pomiar KPI w dniach 61–90 |

## 5.4 Otwarte pytania

> **Przykład ze Spotless:**
> - Na ile dni naprzód można rezerwować? Moduł wyszukiwania przyjął 30 dni, analiza modułu właściciela – 7 dni.
> - Kto i kiedy robi wspólne logowanie (role, tokeny, 2FA)?
> - Jaki front: Blazor czy React/Vue?
