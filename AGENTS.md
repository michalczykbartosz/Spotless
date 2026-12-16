# AGENTS.md – instrukcja dla agenta AI w projekcie Spotless

Ten plik czyta każdy agent AI pracujący w tym repozytorium (Claude Code przez `CLAUDE.md`, a Codex, Cursor
i inne narzędzia bezpośrednio, bo to otwarty standard AGENTS.md). Pisz i odpowiadaj **po polsku**.

## 1. Zanim zaczniesz: stan pracy

Praca agenta nie może przepadać między sesjami. Stan pracy trzymamy w repozytorium, a nie w historii rozmowy.

- Każda gałąź ma swój plik stanu: `docs/agent/stan/<nazwa-gałęzi>.md` (np. gałąź `adrian` → `docs/agent/stan/adrian.md`).
- Na starcie sesji hook `SessionStart` wkleja Ci ten plik do kontekstu. Jeśli go nie widzisz, sam
  uruchom `git branch --show-current` i przeczytaj właściwy plik **przed** jakąkolwiek inną pracą.
- Kontynuuj od sekcji „Następny krok”. Nie pytaj użytkownika, co było robione – to jest w pliku.
- **Aktualizuj plik stanu po każdym zakończonym kroku** i zawsze przed zakończeniem odpowiedzi, jeśli coś
  zmieniłeś w repozytorium. Format i zasady: `docs/agent/CIAGLOSC.md`, szablon: `docs/agent/stan/_SZABLON.md`.
- Edytuj tylko plik stanu **swojej** gałęzi. Plików stanu innych osób nie zmieniaj.

## 2. Czym jest Spotless

„Airbnb dla parkingów”: platforma B2B i B2C do wynajmu niewykorzystanych miejsc parkingowych. Kierowca szybko
rezerwuje miejsce, prywatny właściciel udostępnia swoje miejsce z kaucją i buforem, firma wynajmuje parking
**tylko poza godzinami pracy**, szlaban wpuszcza kierowcę automatycznie (LPR / PIN / aplikacja), a przy zajętym
miejscu system sam proponuje miejsce zastępcze.

Szczegóły: `docs/02-wizja-i-persony.md`, reguły biznesowe: `docs/04-wymagania.md`.
**Nie wymyślaj reguł biznesowych.** Jeśli czegoś nie ma w `docs/04-wymagania.md` ani w kodzie – zapytaj.

## 3. Technologia i polecenia

- Backend: ASP.NET Core **.NET 10**, EF Core 10, PostgreSQL 16 + PostGIS (Docker), Swagger, testy xUnit v3.
- Front: **React + Vite + TypeScript** w `src/Spotless.Web` (`docs/decyzje/ADR-009-front-react-vite.md`).
  Pracuj tylko w `src/Spotless.Web/src/pages/<twój-panel>/`; pliki wspólne frontu zmieniaj małymi PR-ami.
- System zespołu: Windows. Polecenia piszemy tak, żeby działały w Git Bash.

| Cel | Polecenie (z katalogu głównego repo) |
|---|---|
| Baza danych | `docker compose up -d` |
| Build | `dotnet build Spotless.sln` |
| Testy | `dotnet test Spotless.sln` |
| Uruchomienie API | `dotnet run --project src/Spotless.Api` (Swagger: `/swagger`, zdrowie: `/health`) |
| Nowa migracja | skill `migracja-ef` (nigdy „na skróty”) |
| Front – instalacja | `cd src/Spotless.Web && npm install` |
| Front – uruchomienie | `cd src/Spotless.Web && npm run dev` (http://localhost:5173) |
| Front – build | `cd src/Spotless.Web && npm run build` |

Przed stwierdzeniem „gotowe” zawsze uruchom `dotnet build` i `dotnet test`. CI (`.github/workflows/build.yml`)
robi to samo na każdym PR.

## 4. Struktura i właściciele modułów

```
src/Spotless.Api/
  Program.cs              wspólny – rejestracja modułów (zmieniać małymi PR-ami)
  Data/                   wspólne – DbContext, Entities, Configurations, Migrations
  Modules/Search/         Osoba 1 – Wiktor  – wyszukiwanie i rezerwacja
  Modules/Owners/         Osoba 2 – Adrian  – prywatny właściciel, kalendarz, kaucja
  Modules/Companies/      Osoba 3 – Oskar   – parking firmowy B2B poza godzinami pracy
  Modules/Access/         Osoba 4 – Bartosz – szlaban, uprawnienia, dziennik wjazdów
  Modules/Support/        Osoba 5 – Mateusz – zgłoszenia „miejsce zajęte”, miejsca zastępcze
src/Spotless.Web/         front React + Vite (wspólne: App.tsx, layout/, styles/, api/, components/)
  src/pages/kierowca/     Wiktor
  src/pages/wlasciciel/   Adrian
  src/pages/b2b/          Oskar
  src/pages/gate/         Bartosz
  src/pages/wsparcie/     Mateusz
tests/Spotless.Api.Tests/ testy jednostkowe czystych reguł
docs/                     dokumentacja projektowa (zacznij od docs/README.md)
.claude/                  ustawienia agenta, hooki, skille, subagenci
```

Pracuj w module osoby, na której gałęzi jesteś. Zmiana w cudzym module albo w plikach wspólnych
(`Program.cs`, `Data/**`) – najpierw zapytaj użytkownika. Architektura: `docs/03-architektura.md`.

## 5. Konwencje kodu (wzoruj się na istniejących modułach)

- Moduł = folder `Modules/<Nazwa>/` z metodą rozszerzającą `Add<Nazwa>Module(...)` w `<Nazwa>Module.cs`,
  rejestrowaną w `Program.cs`.
- Wartości biznesowe (progi, bufory, limity) trzymamy w klasie `<Nazwa>Options` z `SectionName` – można je
  nadpisać w `appsettings.json`. Nie wpisuj „magicznych liczb” w serwisach.
- Logika bez bazy danych to statyczne „czyste” klasy `*Rules` (np. `OwnerSpotRules`, `SearchRules`,
  `GateDecisionRules`) – każda reguła ma test w `tests/Spotless.Api.Tests/<Nazwa>Tests.cs`.
- Kontroler jest cienki: wywołuje serwis, a wyjątki modułu zamienia na `ValidationProblem` / kod HTTP.
- DTO to `record`, nazwy w kodzie po angielsku (słownik Confluence → kod jest w `README.md`), komunikaty dla
  użytkownika i komentarze po polsku.
- Czas: `DateTimeOffset` w UTC, strefa biznesowa `Europe/Warsaw`. Geografia: `new Point(lng, lat) { SRID = 4326 }`
  – **najpierw długość**.
- Do czasu logowania użytkownika podajemy w trybie Development nagłówkiem `X-User-Id` (klasa `CurrentUser`).
- Styl: `.editorconfig` (UTF-8, LF, 4 spacje; 2 spacje w JSON/YAML/MD).

## 6. Zasady bezpieczeństwa i współpracy (obowiązkowe)

1. **Nie czytaj historii commitów ani konfiguracji Gita** (`git log`, `git show`, `git blame`, `git config`,
   pliki w `.git/`) – zawierają imiona, nazwiska i e-maile. Wolno: `git status`, `git diff`, `git branch`.
2. **Nie czytaj plików spoza folderu projektu** ani plików z sekretami (`.env`, klucze, certyfikaty).
3. **Nie rób `git push`.** Wysyła człowiek. Commituj tylko na wyraźną prośbę; autorem commita jest człowiek
   i to on odpowiada za jego treść.
4. Nie umieszczaj w repo haseł, kluczy API ani innych sekretów.
5. Migracje tylko przez skill `migracja-ef`. Nie edytuj migracji, które są już na `main`.
6. Ważną decyzję zapisz jako ADR w `docs/decyzje/` (wzór: `docs/decyzje/README.md`).
7. Gdy czegoś nie wiesz (reguła, wartość, zakres) – zapytaj, zamiast zgadywać.

Punkty 1–3 są dodatkowo wymuszone w `.claude/settings.json` i hooku `.claude/hooks/guard.mjs`
(opis: `docs/06-bezpieczenstwo-agenta.md`). Jeśli hook zablokuje polecenie, nie próbuj go obchodzić.

## 7. Skille i subagenci

Skille (`.claude/skills/<nazwa>/SKILL.md`, format otwartego standardu Agent Skills):

| Skill | Kiedy | Autor |
|---|---|---|
| `migracja-ef` | zmiana encji / nowa kolumna lub tabela → migracja EF Core | Adrian |
| `nowy-endpoint` | nowy endpoint REST w module (kontroler, DTO, serwis, test) | Bartosz |
| `test-reguly` | test jednostkowy czystej reguły biznesowej (`*Rules`) | Wiktor |
| `przygotuj-pr` | sprawdzenie i opis zmian przed Pull Requestem | Oskar |
| `test-swagger` | ręczny test scenariusza API na danych z `/api/dev/seed` | Mateusz |

Subagenci (`.claude/agents/`): `reviewer` (przegląd zmian, tylko odczyt), `tester` (build + testy, raport),
`analityk-wymagan` (zgodność kodu z regułami z analiz). Opis: `docs/decyzje/ADR-008-subagenci.md`.

## 8. Dokumentacja

Spis treści: `docs/README.md`. Zasady pracy w zespole: `docs/05-zasady-wspolpracy.md`.
