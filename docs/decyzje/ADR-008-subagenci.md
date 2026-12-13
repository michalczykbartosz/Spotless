# ADR-008: Trzech subagentów – reviewer, tester, analityk-wymagan

- Status: przyjęta
- Data: 2026-12-13
- Autor: Mateusz

## Kontekst
Subagent działa w osobnym kontekście, z własnymi instrukcjami i ograniczonym zestawem narzędzi. Opłaca się
tam, gdzie zadanie produkuje dużo „szumu” (logi testów, cały diff) albo wymaga innej roli niż autor kodu.
Liczbę i role mieliśmy ustalić sami.

## Decyzja
| Subagent | Rola | Narzędzia | Dlaczego osobno |
|---|---|---|---|
| `reviewer` | przegląd zmian gałęzi względem `main` (konwencje, bezpieczeństwo, migracje, testy) | Read, Grep, Glob, Bash (tylko odczyt) | recenzja „świeżym okiem”, bez kontekstu autora; nie może nic zmienić |
| `tester` | `dotnet build`, `dotnet test`, testy hooków, analiza błędów | Bash, Read, Grep, Glob | długie logi nie zapychają głównej sesji; zwraca tylko wnioski |
| `analityk-wymagan` | zgodność kodu modułu z RB/WF/KPI z `docs/04-wymagania.md`, konflikty między modułami | Read, Grep, Glob | nasz projekt powstał z 5 analiz – rozbieżności kod ↔ analiza to główne ryzyko |

## Rozważane alternatywy
- Subagent na każdy moduł (5) – dublowałby `AGENTS.md`; moduły różnią się danymi, nie rolą.
- Subagent „implementator” – główna sesja i tak implementuje; osobny kontekst utrudniłby ciągłość pracy.
- Jeden subagent „QA” (przegląd + testy) – mieszałby uprawnienia (recenzent nie powinien uruchamiać poleceń).

## Konsekwencje
- Subagenci też podlegają blokadom (hook `guard.mjs` działa dla ich wywołań narzędzi).
- Pliki: `.claude/agents/*.md`. Testy: `docs/testy/`.
