---
name: test-swagger
description: Uruchamia API Spotless lokalnie, ładuje dane testowe z /api/dev/seed i przechodzi wybrany scenariusz biznesowy wywołaniami HTTP (jak w Swaggerze), porównując odpowiedzi z oczekiwanymi. Użyj, gdy użytkownik chce ręcznie sprawdzić endpoint lub cały scenariusz (np. zgłoszenie „miejsce zajęte”, rezerwacja, wjazd) na działającym API.
---

# Ręczny test scenariusza na działającym API

Autor skilla: Mateusz (moduł Support). Wzór scenariusza: `src/Spotless.Api/Modules/Support/README.md`.

## 1. Przygotuj środowisko
1. Baza: `docker compose up -d` (kontener `spotless-db`, PostGIS). Jeśli Docker nie działa – poproś
   użytkownika o uruchomienie Docker Desktop.
2. API w tle, w trybie Development (migracje wykonają się same):
   ```bash
   ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Spotless.Api --urls http://localhost:5190 > api.log 2>&1 &
   ```
   Poczekaj, aż `curl -s http://localhost:5190/health` zwróci `{"status":"ok"}` (maks. ~60 s, sprawdzaj co kilka sekund).
   Plik `api.log` usuń po teście (nie commitujemy go).
3. Dane testowe: `curl -s -X POST http://localhost:5190/api/dev/seed`.
   Stałe identyfikatory z seeda: kierowca `11111111-1111-1111-1111-111111111111`,
   konsultant `22222222-2222-2222-2222-222222222222`.
   Reset przed kolejnym przebiegiem: `curl -s -X POST http://localhost:5190/api/dev/reset`.

## 2. Ustal scenariusz
Zapytaj użytkownika, jaki scenariusz sprawdzić, albo weź go z kryteriów akceptacji w `docs/04-wymagania.md`.
Wypisz go jako tabelę **przed** wykonaniem:

| Krok | Wywołanie | Oczekiwany wynik (kod HTTP + najważniejsze pola) |
|---|---|---|

## 3. Wykonaj
- Każde wywołanie przez `curl -s -w "\nHTTP %{http_code}\n"`. Użytkownika podajesz nagłówkiem
  `-H "X-User-Id: <guid>"` (do czasu wdrożenia logowania, tylko Development).
- JSON: `-H "Content-Type: application/json" -d '{"...": "..."}'`. Multipart (zdjęcie):
  `-F "Photo=@tests/dane/miejsce-zajete.jpg;type=image/jpeg" -F "Lat=..." -F "Lng=..." -F "Accuracy=10"`.
  Używaj tylko plików z repozytorium – nie sięgaj do plików spoza projektu.
- Identyfikatory z odpowiedzi (np. `reservationId`, `incidentId`) zapisuj i podstawiaj w kolejnych krokach.

Przykład – scenariusz „miejsce zajęte” (moduł Support):
1. `POST /api/dev/reservation` → 200, zapamiętaj `reservationId`, `lat`, `lng`.
2. `POST /api/reservations/{reservationId}/incidents` (kierowca, zdjęcie, GPS z kroku 1, `Accuracy=10`)
   → propozycje miejsc zastępczych (maks. 3, ≤ 500 m – RB-02, RB-03).
3. `POST /api/incidents/{incidentId}/accept` z `{"spotId":"<pierwsza propozycja>"}` → rezerwacja zastępcza 0 zł + zwrot (RB-04).
4. `GET /api/support/kpi` jako konsultant → zgłoszenie policzone w KPI.

## 4. Raport
Tabela: krok | wywołanie | oczekiwane | otrzymane | ✅/❌. Przy ❌ wklej istotny fragment odpowiedzi
i ostatnie linie `api.log`. Nie poprawiaj kodu bez zgody użytkownika – opisz, co jest nie tak.

## 5. Posprzątaj
1. Zatrzymaj API (`kill %1` albo zamknij proces `dotnet` uruchomiony w kroku 1).
2. Usuń `api.log`. Bazę zostaw (dane można wyczyścić `/api/dev/reset`).
3. Zaktualizuj plik stanu `docs/agent/stan/<gałąź>.md` (scenariusz, wynik, znalezione błędy).
