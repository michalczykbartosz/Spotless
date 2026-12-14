# SRS 5. Interfejsy zewnętrzne i model danych

## Co zawiera ta sekcja

- **Interfejsy programistyczne** – API, przez które komunikują się moduły i aplikacje klienckie.
- **Interfejsy z systemami zewnętrznymi** – mapy, płatności, kamery, sterowniki.
- **Interfejs użytkownika** – ogólne wymagania (szczegóły na makietach).
- **Model danych** – encje i ich znaczenie.

## Dlaczego w SRS

Interfejs to kontrakt: jeśli dwa moduły (albo front i backend) inaczej rozumieją format danych, system nie zadziała. PRD mówi tylko, że „kierowca widzi miejsca na mapie”; SRS określa, skąd pochodzą dane, w jakim formacie i jakie są ograniczenia.

## 5.1 Konwencje API

> **Przykład ze Spotless:**
> - REST, dane w JSON, jedno API dla wersji webowej i przyszłej mobilnej.
> - Wartości wyliczeniowe przesyłane jako tekst (`"Opened"`, `"LowConfidence"`), nie liczby.
> - Czas zawsze z informacją o strefie (ISO 8601), w bazie zapisywany w UTC.
> - Błędy: kod HTTP + `{ "message": "…" }` w języku użytkownika (400 – złe dane, 404 – brak zasobu, 409 – konflikt, 429 – za dużo prób).
> - Dokumentacja API generowana automatycznie (Swagger).

## 5.2 Kluczowe endpointy

> **Przykład ze Spotless:**
>
> | Metoda i adres | Co robi | Moduł |
> |---|---|---|
> | `GET /api/search` | wolne miejsca w promieniu na dane godziny | wyszukiwanie |
> | `POST /api/spots` | dodanie miejsca przez właściciela | właściciel |
> | `GET /api/owners/me/spots` | miejsca zalogowanego właściciela | właściciel |
> | `POST /api/companies/{companyId}/off-hours-rule` | reguła udostępniania po godzinach | B2B |
> | `GET /api/access-points/{id}/permissions` | lista tablic dla kontrolera bramy | szlaban |
> | `POST /api/access-points/{id}/events` | odczyt kamery → decyzja i wpis w dzienniku | szlaban |
> | `POST /api/reservations/{id}/incidents` | zgłoszenie „miejsce zajęte” | zgłoszenia |
>
> Pełna, aktualna lista endpointów jest w Swaggerze (`/swagger`) – w SRS trzymamy rejestr najważniejszych kontraktów między modułami.

## 5.3 Systemy zewnętrzne

> **Przykład ze Spotless** (ustalenia ze spotkań 19.11 – płatności – i 02.12 – mapa i geokodowanie):
>
> | System | Do czego | Ograniczenia |
> |---|---|---|
> | OpenFreeMap + MapLibre | wyświetlanie mapy (dane OpenStreetMap) | darmowe, bez kluczy; usługa „tak jak jest” – adres stylu w konfiguracji |
> | GUGiK (zapasowo OnGeo) | zamiana adresu na współrzędne | OnGeo darmowe do 50 000 zapytań/mies. |
> | Google Maps (link) | nawigacja do miejsca | tylko link, bez klucza API |
> | operator płatności (Stripe Connect / PayU) | płatności, kaucje, zwroty | powiadomienia przyjmowane tylko z podpisem; klucz idempotencji |
> | kamery LPR + sterowniki szlabanów | odczyt tablic, otwieranie | Spotless wysyła tylko „otwórz”; zamykanie i bezpieczeństwo bramy po stronie sterownika |

## 5.4 Model danych

> **Przykład ze Spotless:** jedna wspólna baza dla wszystkich modułów (PostgreSQL + PostGIS). Najważniejsze encje:
>
> | Encja | Znaczenie |
> |---|---|
> | `User`, `Company`, `Vehicle` | użytkownicy z rolami, firmy, pojazdy z tablicą |
> | `Parking`, `Spot` | parking i miejsce z lokalizacją (typ `geography`), stawką, kaucją, buforem |
> | `AvailabilityWindow` | jeden kalendarz dla właścicieli prywatnych i reguł firmowych (pole „źródło”) |
> | `Reservation` | jedna tabela dla najmu, przydziału i rezerwacji zastępczej (pole „typ”) |
> | `Payment` | rejestr operacji: opłata, kaucja, kara, zwrot, wypłata |
> | `AccessPoint`, `AccessPermission`, `EntryEvent` | bramy, uprawnienia wjazdu, dziennik wjazdów |
> | `Incident`, `Photo` | zgłoszenia i zdjęcia (ze skrótem, czasem i lokalizacją) |
>
> Decyzje projektowe: jeden kalendarz i jedna tabela rezerwacji zamiast osobnych dla B2B i B2C; płatności jako rejestr operacji (łatwy raport przychodów); dzienniki tylko do dopisywania.

## Czego tu nie piszemy

Szczegółów implementacji (nazwy klas, zapytania SQL). Model danych w SRS opisuje **pojęcia i ich relacje**, a nie fizyczne tabele – te są w migracjach w kodzie.
