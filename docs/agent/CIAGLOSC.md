# Ciągłość pracy agenta – jak to działa i jak tego używać

## Problem

Agent AI „zapomina” wszystko, gdy zamkniesz okno, uruchomisz komputer ponownie, wpiszesz `/clear` albo gdy
kontekst się zapełni. Wymaganie z zadania: nowa sesja ma kontynuować pracę **bez ponownego tłumaczenia**,
stan **nie może zależeć od historii rozmowy**, a agent ma go znać **od początku sesji**, nawet gdy nikt mu
o nim nie przypomni.

## Rozwiązanie (3 elementy)

| Element | Plik | Co robi |
|---|---|---|
| Plik stanu | `docs/agent/stan/<gałąź>.md` | Zwykły plik Markdown w repo: zadanie, zrobione, w toku, następny krok, decyzje. Jest w Gicie, więc przetrwa wszystko. |
| Wczytanie na starcie | `.claude/hooks/session-start.mjs` | Hook `SessionStart` uruchamia się przy starcie, wznowieniu, `/clear` i kompaktowaniu kontekstu. Wkleja agentowi plik stanu bieżącej gałęzi i listę niezacommitowanych zmian. |
| Pilnowanie zapisu | `.claude/hooks/stop-check.mjs` + `AGENTS.md` §1 | `AGENTS.md` każe aktualizować plik po każdym kroku. Hook `Stop` sprawdza, czy po zmianach w plikach agent zaktualizował plik stanu – jeśli nie, każe mu to zrobić przed zakończeniem odpowiedzi. |

Dlaczego plik na gałąź, a nie jeden wspólny: każdy z nas pracuje na swojej gałęzi (`adrian`, `bartosz`,
`wiktor`, `oskar`, `mateusz`). Jeden wspólny plik edytowany przez 5 osób dawałby konflikty przy każdym merge'u.
Osobne pliki nigdy się nie kłócą. Uzasadnienie: `docs/decyzje/ADR-005-ciaglosc-pracy.md`.

## Jak tego używać (instrukcja dla członka zespołu)

**Pierwszy raz na swojej gałęzi**
1. Upewnij się, że masz Node.js (`node --version`, wersja 18 lub nowsza) – hooki są w Node.
2. Uruchom Claude Code w **głównym folderze repo** (tam, gdzie jest `Spotless.sln`).
3. Przy pierwszym uruchomieniu zaakceptuj zaufanie do folderu (workspace trust) – inaczej hooki nie ruszą.
4. Jeśli Twój plik `docs/agent/stan/<twoja-gałąź>.md` już jest – agent od razu go zobaczy. Jeśli nie ma –
   agent sam go utworzy z szablonu `_SZABLON.md`, gdy dasz mu pierwsze zadanie.

**Na co dzień**
- Daj agentowi zadanie normalnie. Agent zapisze je w pliku stanu i będzie go aktualizował po każdym kroku.
- Chcesz przerwać? Po prostu zamknij okno. Plik stanu jest już aktualny (pilnuje tego hook `Stop`).
- Nowa sesja: uruchom `claude` i napisz np. „kontynuuj” albo od razu następne polecenie. Agent zna stan
  z pliku – nie musisz nic tłumaczyć.
- Możesz sam poprawić plik stanu (np. zmienić „Następny krok”) – agent zastosuje się do niego w nowej sesji.
- Commituj plik stanu razem ze swoimi zmianami. Dzięki temu stan przechodzi też na inny komputer.

**Inne narzędzia AI (Copilot, Codex, Cursor, Gemini CLI)**
- Plik stanu to zwykły Markdown w repo, więc może z niego korzystać każdy agent, nie tylko Claude Code.
- Narzędzia, które czytają `AGENTS.md`, dostają w nim polecenie: na starcie przeczytaj
  `docs/agent/stan/<gałąź>.md`, a po każdym kroku go zaktualizuj.
- Hooki to dodatek Claude Code: automatycznie wklejają stan i pilnują jego zapisu. W innych narzędziach
  ciągłość opiera się tylko na instrukcji z `AGENTS.md`. Jeśli agent jej nie wykona, napisz mu
  „przeczytaj plik stanu” – stan i tak jest w repo, a nie w historii rozmowy.

**Czego nie robić**
- Nie edytuj plików stanu innych osób.
- Nie wpisuj do pliku stanu haseł, kluczy ani danych osobowych.
- Nie trzymaj w „Zrobione” całej historii – zostaw ostatnie ~15 punktów, starsze usuń (szczegóły są w commitach).

## Jak sprawdzić, że działa (demo na prezentacji)

1. Daj agentowi zadanie z dwoma krokami, np. „Dodaj test ceny za 30 minut (RB-05), a potem test czasu
   dojścia dla 1 km (WF-01)”.
2. Po pierwszym kroku przerwij (`Esc`) i zamknij okno albo wpisz `/clear`.
3. Otwórz nową sesję i napisz tylko „kontynuuj” (albo zapytaj „co teraz robisz?”).
4. Agent powinien sam powiedzieć, co zostało zrobione i od czego kontynuuje – bez Twojej pomocy.

Testy automatyczne hooków: `node --test .claude/hooks/session-start.test.mjs`.

## Rozwiązywanie problemów

| Objaw | Przyczyna / rozwiązanie |
|---|---|
| Agent nie widzi stanu na starcie | Claude Code uruchomiony poza głównym folderem repo albo folder niezaufany. Wpisz `/hooks`, żeby sprawdzić, czy hooki są wczytane. |
| `node: command not found` w hooku | Brak Node.js w PATH. Zainstaluj Node LTS i uruchom terminal ponownie. |
| Agent tworzy plik o dziwnej nazwie | Nazwa pliku powstaje z nazwy gałęzi (`feature/x` → `feature-x.md`). Sprawdź `git branch --show-current`. |
| Hook `Stop` ciągle przypomina | Masz niezacommitowane zmiany nowsze niż plik stanu. Niech agent zaktualizuje plik stanu albo zacommituj zmiany. |
