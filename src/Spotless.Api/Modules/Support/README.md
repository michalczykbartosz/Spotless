# Moduł Support – „miejsce zajęte” (Osoba 5, Mateusz)

Kierowca zastaje opłacone miejsce zajęte → zgłasza je jednym przyciskiem (zdjęcie + GPS) → dostaje
do 3 najbliższych wolnych miejsc do 500 m → akceptuje → darmowa rezerwacja zastępcza i zwrot za pierwotną.
Bez kontaktu z obsługą. Konsultant dostaje tylko wyjątki.

## Endpointy

| Metoda | Adres | Co robi | Analiza |
|---|---|---|---|
| POST | `/api/reservations/{id}/incidents` | zgłoszenie (multipart: `Photo`, `Lat`, `Lng`, `Accuracy`) → propozycje | WF-01, WF-02, WF-03 |
| GET | `/api/incidents/{id}/proposals` | odśwież propozycje | WF-03 |
| POST | `/api/incidents/{id}/accept` | `{ "spotId": "..." }` → rezerwacja zastępcza 0 zł + zwrot | WF-04 |
| GET | `/api/support/incidents/open` | konsola konsultanta: zgłoszenia u konsultanta | WF-05 |
| GET | `/api/support/kpi?days=30` | KPI-1 (R10), KPI-2 (automat), KPI-3 (nadużycia) | WF-06 |
| POST | `/api/dev/seed`, `/api/dev/reservation`, `/api/dev/reset` | dane testowe (tylko Development) | – |

## Reguły (wartości w `SupportOptions`, można nadpisać w appsettings, sekcja `Support`)

- **RB-01** zgłoszenie od 15 min przed początkiem do końca rezerwacji; telefon ≤ 100 m od miejsca; GPS gorszy niż 50 m albo brak → do konsultanta
- **RB-02** miejsce zastępcze: aktywne, wolne do końca rezerwacji + bufor właściciela, ≤ 500 m w linii prostej (PostGIS)
- **RB-03** najpierw pula ogólna po odległości, pula awaryjna (`IsEmergencyPool`) tylko gdy ogólna pusta; maks. 3
- **RB-04** rezerwacja zastępcza za 0 zł, zwrot (`Payment` typu `Refund`) za pierwotną
- **RB-05** maks. 2 zgłoszenia obsłużone automatycznie w 30 dni, kolejne → konsultant
- **RB-06** zgłoszone miejsce dostaje status `Suspended` i znika z wyszukiwania

## Test w Swaggerze (tryb Development)

Dopóki nie ma logowania, użytkownika podajesz w nagłówku **X-User-Id** (pole jest przy każdym endpoincie).

1. `POST /api/dev/seed` – parkingi w Łodzi + kierowca `11111111-1111-1111-1111-111111111111` i konsultant `22222222-2222-2222-2222-222222222222`
2. `POST /api/dev/reservation` – opłacona rezerwacja od teraz na 2 h; zapamiętaj `reservationId`, `lat`, `lng`
3. `POST /api/reservations/{reservationId}/incidents` – X-User-Id = kierowca, dowolne zdjęcie, `Lat`/`Lng` z kroku 2, `Accuracy` = 10
4. `POST /api/incidents/{incidentId}/accept` – `spotId` z pierwszej propozycji
5. `GET /api/support/kpi` – X-User-Id = konsultant
6. `POST /api/dev/reset` – żeby testować od nowa

## Do zrobienia

- WF-07 kontrola następcza (flagi, kolejka zdjęć do przeglądu)
- RB-07 blokada propozycji na 3 min dla jednego kierowcy
- przywracanie miejsca `Suspended` → `Active` po końcu rezerwacji (zadanie w tle)
- uprawnienie wjazdu dla rezerwacji zastępczej – razem z modułem Access (Bartosz)
- po dodaniu logowania: usunąć nagłówek X-User-Id z `CurrentUser`
