# Spotless – frontend (React + Vite + TypeScript)

Widoki webowe (desktop) dla pięciu person. Decyzja: `docs/decyzje/ADR-009-front-react-vite.md`.

## Wymagania

Docker Desktop, .NET 10 SDK, Node.js 20+ (LTS, https://nodejs.org).

## Jak uruchomić całość

```bash
# 1. baza (z katalogu głównego repo)
docker compose up -d

# 2. API – profil http, port 5190 (migracje odpalają się same w Development)
dotnet run --project src/Spotless.Api --launch-profile http

# 3. dane demo (raz) – albo przycisk „Wczytaj dane demo” na stronie głównej
curl -X POST http://localhost:5190/api/dev/seed

# 4. front (drugi terminal)
cd src/Spotless.Web
cp .env.example .env        # opcjonalnie, domyślnie i tak jest http://localhost:5190
npm install
npm run dev                 # http://localhost:5173
```

Inne polecenia: `npm run build` (sprawdzenie typów + build do `dist/`), `npm run lint` (oxlint).

## Panele i właściciele

| Adres | Persona | Folder | Osoba |
|---|---|---|---|
| `/` | strona główna | `src/pages/home/` | wspólne |
| `/kierowca` | Tomasz, kierowca | `src/pages/kierowca/` | Wiktor |
| `/wlasciciel` | Anna, właścicielka | `src/pages/wlasciciel/` | Adrian |
| `/b2b` | Piotr, Office Manager | `src/pages/b2b/` | Oskar |
| `/gate` | Jan, szef ochrony | `src/pages/gate/` | Bartosz |
| `/wsparcie` | Magda, konsultantka | `src/pages/wsparcie/` | Mateusz |

**Każdy pracuje tylko w swoim folderze `src/pages/<panel>/`.** Nowe zakładki i ekrany dodajesz w swoim
`<Panel>Routes.tsx`. Pliki wspólne (`App.tsx`, `layout/`, `styles/`, `api/`, `components/`, `package.json`)
zmieniamy tylko małymi, uzgodnionymi PR-ami. Nowe zależności npm tylko po uzgodnieniu na grupie.

## Struktura

```
src/
  main.tsx            montuje aplikację z routerem
  App.tsx             tylko trasy najwyższego poziomu (WSPÓLNY)
  api/client.ts       apiGet / apiPost / apiPut / apiDelete, nagłówek X-User-Id, ApiError
  api/demo.ts         stałe ID z danych demo
  api/format.ts       daty (Europe/Warsaw) i kwoty
  components/         Card, StatTile, ApiStatus, Loader, ErrorBox, ComingSoon, PanelNav, TodoBox,
                      DevIdField, useApi, useStoredState
  layout/             górny pasek (logo, 5 paneli, status API)
  styles/tokens.css   kolory, czcionki, promienie z makiet
  styles/global.css   reset i klasy pomocnicze (.btn, .badge, .table, .card…)
  pages/<panel>/      strony danej osoby + mock.ts z danymi przykładowymi
```

### Jak przenieść makietę

- Blok HTML → komponent `.tsx`, `class` → `className`, style inline → klasy w `<panel>.css`
  korzystające ze zmiennych z `tokens.css`.
- Dane: najpierw `mock.ts`, potem podmiana na `useApi(...)` tam, gdzie jest endpoint:

  ```tsx
  const { data, error, loading, reload } = useApi<MojTyp>('/api/...', { userId: CONSULTANT_ID });
  ```

- Komponent przydatny wszystkim: najpierw zrób go u siebie, a do `components/` przenieś osobnym małym PR.

## Użytkownik i ID w trybie dev

Logowania jeszcze nie ma. Backend w Development rozpoznaje użytkownika po nagłówku `X-User-Id`
(`apiGet(path, { userId })`). Seed tworzy ze stałym ID tylko:

- kierowcę Ewę: `11111111-1111-1111-1111-111111111111`,
- konsultantkę Magdę: `22222222-2222-2222-2222-222222222222`.

Firma, parkingi i bramy mają losowe ID. `/gate` bierze parkingi z wyników wyszukiwania. `/b2b` i `/wlasciciel`
mają pole „ID (dev)” zapamiętywane w przeglądarce:

```bash
# ID firmy demo
docker exec spotless-db psql -U spotless -d spotless -tAc "select \"Id\" from \"Companies\" where \"Name\" like '[DEMO]%'"

# testowy właściciel (seed go nie tworzy)
docker exec spotless-db psql -U spotless -d spotless -c "insert into \"Users\" (\"Id\",\"Email\",\"Role\",\"FullName\",\"CreatedAt\") values ('33333333-3333-3333-3333-333333333333','wlasciciel@demo.pl','PrivateOwner','Anna (demo)',now())"
```

## Typowe problemy

- **„Brak połączenia z API”**: API nie działa albo działa na innym porcie (sprawdź `VITE_API_URL` w `.env`).
- **Błąd CORS w konsoli**: front musi działać na porcie 5173, 3000 albo 5000 (te są w `appsettings.json`).
- **401**: brak nagłówka `X-User-Id`, czyli panel nie wysłał ID użytkownika (albo takiego użytkownika nie ma).
- **403 w `/wsparcie`**: użyj ID konsultantki z seeda.
- **Puste dane**: nie wykonano `POST /api/dev/seed`.
- **Mapa się nie wczytuje**: OpenFreeMap niedostępny albo brak WebGL. Lista wyników działa bez mapy.
