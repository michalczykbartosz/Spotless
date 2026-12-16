---
name: przygotuj-pr
description: Sprawdza zmiany na gałęzi przed Pull Requestem do main (build, testy, zakres zmian, migracje, sekrety, plik stanu) i przygotowuje opis PR według szablonu zespołu. Użyj, gdy użytkownik mówi, że skończył zadanie, chce zrobić PR, merge do main albo pyta, czy może już wysłać zmiany.
---

# Przygotowanie Pull Requesta

Autor skilla: Oskar (moduł Companies). Wynik: raport „gotowe / do poprawy” i gotowy opis PR do wklejenia.
Skill **nie** robi commita, pusha ani PR – to robi człowiek.

## 1. Zakres zmian
1. `git branch --show-current` – nie pracujemy bezpośrednio na `main`. Jeśli to `main`, zatrzymaj się.
2. `git fetch origin`, potem `git status -sb` – jeśli gałąź jest za `origin/main`, poproś użytkownika
   o `git merge origin/main` przed PR (zasady: `docs/05-zasady-wspolpracy.md`).
3. `git diff --stat origin/main...HEAD` oraz `git status` (zmiany niezacommitowane).
   Nie używaj `git log` – jest zablokowany (dane autorów).
4. Sprawdź, czy zmiany dotyczą modułu tej osoby. Zmiany w cudzym module albo w plikach wspólnych
   (`Program.cs`, `Data/**`, `.claude/settings.json`) wypisz osobno – wymagają uzgodnienia z zespołem.

## 2. Kontrole (każdą oznacz ✅ / ❌ w raporcie)
| # | Kontrola | Jak |
|---|---|---|
| 1 | Build | `dotnet build Spotless.sln -c Release` bez błędów |
| 2 | Testy | `dotnet test Spotless.sln -c Release` – wszystkie zielone (to samo robi CI) |
| 3 | Migracje | nowe pliki w `Data/Migrations/`? Jeśli tak: jedna migracja na zmianę, opisowa nazwa, zrobiona na aktualnym `main` (skill `migracja-ef`) |
| 4 | Sekrety | w `git diff origin/main...HEAD` brak haseł, kluczy, tokenów, plików `.env`; connection string tylko lokalny z `docker-compose.yml` |
| 5 | Testy nowych reguł | każda nowa/zmieniona klasa `*Rules` ma testy (skill `test-reguly`) |
| 6 | Konwencje | wg `AGENTS.md` §5: Options zamiast stałych, cienkie kontrolery, komunikaty po polsku |
| 7 | Dokumentacja | nowy endpoint w `docs/03-architektura.md`; ważna decyzja jako ADR w `docs/decyzje/` |
| 8 | Plik stanu | `docs/agent/stan/<gałąź>.md` aktualny (zadanie zamknięte lub opisany następny krok) |

Do szczegółowego przeglądu kodu możesz wywołać subagenta `reviewer`, a do builda i testów – `tester`.

## 3. Opis PR (format z `.github/pull_request_template.md`)
```markdown
## Co zmienia ten PR
- <punkt 1 – co i dlaczego, z numerem WF/RB>

## Który moduł / osoba
<Modules/Nazwa> – <imię>

## Czy jest nowa migracja bazy?
- [x] nie
- [ ] tak – zrobiona na najnowszym `main`

## Jak sprawdzić
1. <kroki dla recenzenta, np. scenariusz w Swaggerze>
```
Jeśli w PR współpracowało kilka osób, przypomnij o liniach `Co-authored-by:` na końcu opisu commita
(po pustej linii) – dane wpisuje człowiek, agent ich nie zna i nie szuka.

## 4. Raport dla użytkownika
1. Tabela kontroli ✅/❌ z krótkim komentarzem przy ❌ i propozycją poprawki.
2. Gotowy opis PR w bloku kodu.
3. Zdanie: „Możesz zrobić push i otworzyć PR” albo lista rzeczy do poprawy.
4. Zaktualizuj plik stanu.
