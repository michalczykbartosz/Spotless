# 004. Baza danych: PostgreSQL 16 z PostGIS

- **Status:** przyjęta
- **Data:** 2026-12-07
- **Autor:** Adrian Kida

## Kontekst

Większość funkcji Spotless zależy od lokalizacji: wyszukiwanie miejsc w promieniu 1 km od celu, miejsce zastępcze do 500 m, zgłoszenie tylko z odległości ≤ 100 m. Jednocześnie dane są mocno relacyjne: rezerwacja łączy kierowcę, pojazd, miejsce, płatność i uprawnienie wjazdu.

## Decyzja

**PostgreSQL 16 z rozszerzeniem PostGIS**, uruchamiany lokalnie przez Docker (`postgis/postgis:16-3.4`). Lokalizacje zapisujemy jako typ `geography` (punkt, WGS84) z indeksem przestrzennym GiST. Dostęp z aplikacji przez Entity Framework Core (Npgsql + NetTopologySuite).

## Rozważane alternatywy

- **MySQL** – ma funkcje przestrzenne, ale uboższe niż PostGIS.
- **SQL Server** – płatny poza wersjami deweloperskimi.
- **MongoDB** – wygodny dla dokumentów, ale potrzebujemy kluczy obcych i transakcji (np. żeby dwie osoby nie zarezerwowały tego samego miejsca).
- **Liczenie odległości w kodzie** – trzeba by pobierać wszystkie miejsca z bazy; nie skaluje się.

## Uzasadnienie

PostGIS to branżowy standard danych przestrzennych. Zapytania „w promieniu” (`ST_DWithin`) i odległości (`ST_Distance`) liczy sama baza, w metrach, z uwzględnieniem krzywizny Ziemi, a indeks GiST utrzymuje je szybkie przy dużej liczbie miejsc. Wszystko darmowe i bez limitów zapytań.

## Konsekwencje

- Każdy w zespole uruchamia identyczną bazę jednym poleceniem `docker compose up -d`.
- Struktura bazy jest tworzona z kodu przez migracje EF Core i wersjonowana w repozytorium.
- Czas w bazie zapisujemy zawsze w UTC.
