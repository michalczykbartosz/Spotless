# Zasady współpracy w zespole

## Zespół i obszary

| Osoba | Gałąź | Moduł | Elementy pracy z agentem AI (to zadanie) |
|---|---|---|---|
| Adrian Kida | `adrian` | Owners | `AGENTS.md`, `CLAUDE.md`, ustalenia (docs/01), skill `migracja-ef` |
| Bartosz Michalczyk | `bartosz` | Access | blokady agenta (`.claude/settings.json`, `guard.mjs`), skill `nowy-endpoint` |
| Wiktor Kościółek | `wiktor` | Search | ciągłość pracy (hooki SessionStart/Stop, pliki stanu), skill `test-reguly` |
| Oskar Jakubiec | `oskar` | Companies | wizja, architektura, skill `przygotuj-pr` |
| Mateusz Karpiuk | `mateusz` | Support | subagenci, wymagania, zasady współpracy, skill `test-swagger` |

## Gałęzie i Pull Requesty

1. `main` = zawsze działający kod. Nikt nie pushuje do `main` bezpośrednio.
2. Każdy pracuje na **swojej gałęzi** (tabela wyżej). Większe, osobne zadanie można robić na
   `feature/<krótki-opis>` odbitej od swojej gałęzi.
3. Codziennie (i zawsze przed PR) wciągnij `main` do swojej gałęzi:
   ```bash
   git checkout main && git pull
   git checkout <twoja-gałąź> && git merge main
   ```
4. Gotowe → Pull Request do `main` (szablon `.github/pull_request_template.md`), CI musi być zielone
   (`dotnet build` + `dotnet test`), ktoś z zespołu rzuca okiem i robi merge.
5. Małe PR-y, często. Przed PR można użyć skilla `przygotuj-pr` i subagenta `reviewer`.

## Commity i autorstwo

- **Każda osoba commituje własny wkład** ze swojego konta. Z historii commitów musi wynikać, kto jest
  autorem każdego skilla.
- Gdy nad elementem pracowało kilka osób, na końcu opisu commita, **po pustej linii**, dopisujemy dla każdej
  współpracującej osoby linię:
  ```
  Co-authored-by: Imię Nazwisko <adres-email-z-konta-GitHub>
  ```
  Adres musi być tym z konta GitHub danej osoby (wtedy GitHub przypisze współautorstwo).
- Opis commita: `typ(zakres): co i po co`, np. `feat(owners): walidacja bufora 15/30/45 min`,
  `docs(agent): instrukcja ciągłości pracy`, `test(search): RB-04 granulacja`.
  Typy: `feat`, `fix`, `test`, `docs`, `refactor`, `chore`.

## Praca z agentem AI

- **Za treść każdego commita odpowiada osoba, która go wykonuje** – także wtedy, gdy treść przygotował agent.
  Przed commitem przeczytaj zmiany (`git diff`) i zrozum je.
- Agent nie robi `git push` (wymuszone w `.claude/settings.json`) i commituje tylko na wyraźną prośbę.
- Agent nie czyta historii commitów, konfiguracji Gita, plików spoza projektu ani sekretów
  (`docs/06-bezpieczenstwo-agenta.md`). Nie wyłączaj tych blokad w `settings.local.json`.
- Stan pracy agenta trzymamy w `docs/agent/stan/<gałąź>.md` i commitujemy go razem ze zmianami
  (`docs/agent/CIAGLOSC.md`). Każdy edytuje tylko swój plik stanu.
- Prywatne ustawienia Claude Code: `.claude/settings.local.json` (w `.gitignore`).

## Pliki wspólne i konflikty

- Pliki wspólne: `Program.cs`, `Data/**` (encje, konfiguracje, migracje, `SpotlessDbContext.cs`),
  `AGENTS.md`, `.claude/settings.json`. Zmieniamy je małymi PR-ami i dajemy znać na grupie.
- Migracje – zawsze przez skill `migracja-ef` (najpierw najnowszy `main`, jedna migracja na zmianę).
- Ważniejsze decyzje zapisujemy jako ADR w `docs/decyzje/` (z uzasadnieniem i alternatywami).

## Sekrety

Nie umieszczamy w repozytorium haseł, kluczy API, tokenów ani innych sekretów. Lokalne wartości trzymamy
w `.env` (ignorowany przez Gita) albo w `dotnet user-secrets`. Hasło `spotless` w `docker-compose.yml`
dotyczy wyłącznie lokalnej bazy deweloperskiej.
