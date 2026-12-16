# ADR-007: Technologia frontu – decyzja otwarta

- Status: zastąpiona przez ADR-009 (`ADR-009-front-react-vite.md`, 2026-12-16)
- Data: 2026-12-13
- Autor: Oskar

## Kontekst
Backend (REST API) jest wspólny dla wersji web i późniejszej mobilnej. Makiety interfejsów są gotowe
(strona główna, wyszukiwarka z mapą, panel gospodarza, panel B2B, GateKeeper, centrum incydentów).

## Opcje do wyboru
- **Blazor** (C#) – jeden język z backendem, łatwiejsze współdzielenie DTO.
- **React lub Vue** (TypeScript) – większy ekosystem map i komponentów, łatwiejsza droga do mobile.
- Mapa w obu przypadkach: MapLibre + OpenFreeMap (bez kluczy API).

## Stan
Nie zdecydowano. Do czasu decyzji agent **nie tworzy frontu** i nie dodaje zależności frontowych.
Decyzję zapiszemy jako nowy ADR, który zastąpi ten.
