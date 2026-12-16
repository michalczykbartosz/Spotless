# Stan pracy – gałąź `front-szkielet`

> Plik czyta agent na starcie każdej sesji (hook SessionStart). Agent aktualizuje go po każdym kroku.
> Człowiek może go poprawić ręcznie w dowolnej chwili. Instrukcja: `docs/agent/CIAGLOSC.md`.

**Ostatnia aktualizacja:** 2026-12-16
**Osoba / moduł:** Adrian – szkielet frontu `src/Spotless.Web` (wspólny)

## Bieżące zadanie
Szkielet frontu React + Vite + TS według planu `plan-front-szkielet.md` (od użytkownika): strona główna,
5 paneli person z podtrasami, w każdym panelu wywołanie API, ADR-009. **Zrobione – czeka na commit i PR (użytkownik).**

## Zrobione
- Projekt Vite (create-vite 9, React 19, TS 7 strict, Vite 8, oxlint zamiast ESLint) + react-router-dom 7, maplibre-gl 6.
- Tokeny/style, index.html z czcionkami, favicon, `api/` (client, demo, format), `components/` (Card, StatTile,
  ApiStatus, Loader, ErrorBox, ComingSoon, PanelNav, TodoBox, DevIdField, useApi, useStoredState).
- AppLayout, App.tsx (7 tras), 5 × `<Panel>Routes.tsx`, strona główna, 5 paneli (mock.ts + „Do zrobienia”).
- Mapa ładowana leniwie (osobny chunk ok. 1 MB, tylko `/kierowca`).
- `npm run build`, `tsc -b`, `npm run lint` – bez błędów i ostrzeżeń.
- Test ręczny z API (curl, Origin localhost:5173): seed, search, access-points, events (GET i POST), support kpi
  i incidents/open, owners 403, companies 404 i reguła firmy demo – kształty zgodne z typami w panelach, CORS
  i preflight z `X-User-Id` działają. Serwer dev serwuje wszystkie trasy. **Nie sprawdzono wyglądu w przeglądarce**
  (brak przeglądarki w środowisku agenta) – do obejrzenia przez użytkownika.
- Dokumentacja: ADR-009, ADR-007 „zastąpiona”, `docs/decyzje/README.md`, `AGENTS.md` (§3, tabela poleceń, §4),
  `README.md` (sekcja Frontend), `.gitignore` (`node_modules/`, `src/Spotless.Web/dist/`), `src/Spotless.Web/README.md`.
- `dotnet build` / `dotnet test` (Debug i Release): 0 błędów, 110/110 testów.

## W toku
- (brak)

## Następny krok
1. Użytkownik: obejrzeć `npm run dev` w przeglądarce, commit, push, PR do `main`, potem wiadomość do zespołu
   (sekcja 12 planu).

## Decyzje i ustalenia z użytkownikiem
- Front: React + Vite + TS, MapLibre + OpenFreeMap, czysty CSS z tokenami (plan użytkownika, zamyka ADR-007).
- Tylko 6 ekranów desktop, bez mobile. B2B bez importu urlopów i Fair-Share.
- `/gate`: parking wybierany z wyników `/api/search` (mają `parkingId`), bo seed nie ma stałych ID.
- `/wlasciciel` i `/b2b`: pole „ID (dev)” zapamiętane w `localStorage`; SQL do ID firmy i testowego właściciela
  w `src/Spotless.Web/README.md`.
- Agent nie robi commitów ani push.

## Otwarte pytania / blokery
- `docs/decyzje/README.md` wymienia `ADR-008-subagenci.md`, a w repo nie ma tego pliku ani folderu `.claude/agents/`
  (istniało przed tą gałęzią – do wyjaśnienia w zespole).
