# Dokumentacja projektu Spotless

Kod: `src/`, instrukcja dla agentów AI: `/AGENTS.md`. Folder ma dwie części: dokumentację wymagań (PRD i SRS) oraz dokumentację pracy z agentem AI.

## Część 1 – PRD i SRS

W tym folderze zespół Spotless ustala, co powinno znaleźć się w dokumencie **PRD** (Product Requirements Document), a co w **SRS** (Software Requirements Specification). Każdą sekcję ilustrujemy przykładem z naszego projektu – platformy do wynajmu wolnych miejsc parkingowych (prywatnych B2C i firmowych B2B).

### Jak czytać

1. [Czym różni się PRD od SRS](01-prd-vs-srs.md) – funkcje dokumentów, odbiorcy, poziom szczegółu.
2. [Podział informacji](02-podzial-informacji.md) – tabela: który element trafia do którego dokumentu i dlaczego.
3. Proponowana zawartość **PRD** (`prd/`) i **SRS** (`srs/`) – każda sekcja ma opis, uzasadnienie i przykład ze Spotless.
4. [Decyzje zespołu](decyzje/) – ważniejsze decyzje w formacie ADR, z uzasadnieniem.

### Struktura

| Plik | Zawartość | Odpowiada |
|---|---|---|
| `01-prd-vs-srs.md` | różnice między PRD i SRS | cały zespół |
| `02-podzial-informacji.md` | element → dokument → uzasadnienie → przykład | cały zespół |
| `prd/01-problem-cel-i-model-biznesowy.md` | problem, wizja, cele SMART, przychody | Oskar Jakubiec |
| `prd/02-uzytkownicy-i-persony.md` | grupy użytkowników, persony | Adrian Kida |
| `prd/03-zakres-i-funkcjonalnosci.md` | funkcjonalności, historyjki, MVP, poza zakresem | Wiktor Kościółek |
| `prd/04-metryki-sukcesu.md` | miary sukcesu i KPI | Mateusz Karpiuk |
| `prd/05-zalozenia-ryzyka-i-harmonogram.md` | założenia, ryzyka, kamienie milowe | Oskar Jakubiec |
| `srs/01-wprowadzenie-i-kontekst.md` | cel SRS, słownik, aktorzy, systemy zewnętrzne | Adrian Kida |
| `srs/02-wymagania-funkcjonalne.md` | wymagania funkcjonalne z kryteriami | Bartosz Michalczyk |
| `srs/03-reguly-biznesowe-i-kryteria-akceptacji.md` | reguły biznesowe, scenariusze akceptacyjne | Bartosz Michalczyk |
| `srs/04-wymagania-jakosciowe.md` | wydajność, dostępność, bezpieczeństwo, RODO | Mateusz Karpiuk |
| `srs/05-interfejsy-i-dane.md` | REST API, model danych, integracje | Wiktor Kościółek |
| `decyzje/` | rejestr decyzji (ADR) | autor podany w każdej decyzji |

### Konwencje

- Przykłady z projektu oznaczamy blokiem **„Przykład ze Spotless”**.
- Identyfikatory wymagań w SRS mają prefiks modułu (`SR`, `OW`, `B2B`, `AC`, `SUP`), żeby nie powtarzały się między osobami.
- Każda decyzja zespołu to osobny plik w `decyzje/` według [szablonu](decyzje/000-szablon.md).
- Wspólnie opracowane pliki commitujemy z liniami `Co-authored-by:` dla wszystkich współautorów.

## Część 2 – praca z agentem AI

| Plik | Zawartość | Właściciel |
|---|---|---|
| [01-czego-potrzebuje-agent.md](01-czego-potrzebuje-agent.md) | ustalenia zespołu: czego potrzebuje agent AI, standardy, uzasadnienie | Adrian |
| [02-wizja-i-persony.md](02-wizja-i-persony.md) | wizja produktu, źródła podaży, persony, granice systemu | Oskar |
| [03-architektura.md](03-architektura.md) | architektura, moduły, model danych, przepływ, endpointy | Oskar |
| [04-wymagania.md](04-wymagania.md) | reguły biznesowe, wymagania i KPI z analiz – wyciąg dla zespołu i agenta | Mateusz |
| [05-zasady-wspolpracy.md](05-zasady-wspolpracy.md) | gałęzie, PR, commity, `Co-authored-by`, praca z agentem | Mateusz |
| [06-bezpieczenstwo-agenta.md](06-bezpieczenstwo-agenta.md) | blokady agenta (Git, sekrety, pliki spoza projektu, push) | Bartosz |
| [agent/CIAGLOSC.md](agent/CIAGLOSC.md) | ciągłość pracy agenta między sesjami – jak działa i jak używać | Wiktor |
| [agent/stan/](agent/stan/) | pliki stanu pracy agenta – po jednym na gałąź | każdy swój |
| [decyzje/](decyzje/README.md) | decyzje (ADR) z uzasadnieniem | autor decyzji |
| [testy/](testy/README.md) | przebieg testów skilli, subagentów i ciągłości pracy, wyniki, poprawki | każdy swój |

Skille agenta: `.claude/skills/`, subagenci: `.claude/agents/`, ustawienia i hooki: `.claude/`.
