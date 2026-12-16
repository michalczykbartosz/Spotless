# ADR-009: Front w React + Vite + TypeScript

- Status: przyjęta
- Data: 2026-12-16
- Autor: Adrian

## Kontekst
ADR-007 zostawił technologię frontu jako decyzję otwartą. Makiety interfejsów są gotowe (14 ekranów desktop
i mobile), a zespół potrzebuje szybko działającego demo dla prowadzącego. Backend to czyste REST API
(kontrolery + Swagger), wspólne dla wersji web i przyszłej aplikacji mobilnej. CORS w `appsettings.json`
przepuszcza już `http://localhost:5173` (domyślny port Vite). Mapa jest ustalona osobno: MapLibre + OpenFreeMap.

## Decyzja
- Front w **React + Vite + TypeScript** (`strict`), routing **react-router-dom**.
- Style: **czysty CSS + zmienne CSS** (`src/styles/tokens.css`) z kolorami i czcionkami z makiet.
  Bez Tailwinda i bibliotek UI, bo makiety są w zwykłym HTML/CSS i tak się je najprościej przenosi.
- Mapa: **maplibre-gl** ze stylem OpenFreeMap `https://tiles.openfreemap.org/styles/liberty` (bez klucza API).
- HTTP: własne `apiGet/apiPost/apiPut` na `fetch` (`src/api/client.ts`), bez axios i react-query.
- Kod w `src/Spotless.Web`. Każda osoba ma jeden folder `src/pages/<panel>/` z własnym plikiem podtras
  `<Panel>Routes.tsx`. `App.tsx` ma tylko trasy najwyższego poziomu, więc nowe zakładki nie wymagają zmian
  w plikach wspólnych.
- Na razie tylko widoki desktop (6 ekranów). Mobile później, osobną decyzją.

## Rozważane alternatywy
- **Blazor** – jeden język z backendem, ale mniejszy ekosystem map, trudniejsza droga do mobile i zespół
  musiałby się go uczyć.
- **Vue** – podobne możliwości jak React, ale mniej przykładów z MapLibre i mniejsze doświadczenie zespołu.
- **Razor Pages** – nie pasuje do czystego REST API i przyszłej aplikacji mobilnej.

## Konsekwencje
- W repo jest drugi język (TypeScript), a do frontu potrzebny jest Node.js 20+ (LTS).
- Brak logowania na tym etapie: panele wysyłają nagłówek `X-User-Id` (tryb Development) ze stałymi ID z seeda
  albo z pola „ID (dev)”.
- Zależności npm są wspólne (`package.json`) – nowe dodajemy tylko po uzgodnieniu na grupie.
- CI (`.github/workflows/build.yml`) na razie buduje tylko backend.
- Zastępuje ADR-007.
