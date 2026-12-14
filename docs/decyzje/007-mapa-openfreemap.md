# 007. Mapa: OpenFreeMap + MapLibre zamiast Google Maps

- **Status:** przyjęta
- **Data:** 2026-12-02
- **Autor:** Wiktor Kościółek

## Kontekst

Główny ekran kierowcy to mapa pełnoekranowa z wolnymi miejscami. Mapa będzie wyświetlana bardzo często, a projekt nie ma budżetu na płatne API.

## Decyzja

Mapę wyświetlamy z **OpenFreeMap** (dane OpenStreetMap) biblioteką **MapLibre**. Wyszukiwanie adresu – usługa **GUGiK**, zapasowo OnGeo. Miejsca w promieniu i odległości liczymy we własnej bazie (PostGIS). Nawigację do miejsca realizuje link do Google Maps.

## Rozważane alternatywy

- **Google Maps jako mapa w aplikacji** – dobra jakość, ale darmowy limit to ok. 10 000 zapytań miesięcznie na usługę.
- **Kafelki prosto z serwerów OpenStreetMap** – zasady OSM zabraniają intensywnego użycia w aplikacjach bez zgody.
- **Mapbox** – darmowy limit, potem płatne; wymaga klucza API.

## Uzasadnienie

OpenFreeMap jest darmowy, bez limitu wyświetleń i bez kluczy API, a MapLibre działa na webie oraz na Androidzie i iOS – pasuje do założenia web-first z późniejszą aplikacją mobilną.

## Konsekwencje

- Ryzyko: usługa działa „tak jak jest” i może zostać zmieniona lub wyłączona. Adres stylu mapy trzymamy w konfiguracji, więc zmiana dostawcy nie wymaga zmian w kodzie.
- Odległości w linii prostej z PostGIS; czas dojścia pieszo przybliżamy jako odległość × 1,3.
