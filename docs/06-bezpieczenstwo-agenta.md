# Bezpieczeństwo pracy agenta – blokady

Zadanie wymaga zablokowania agentowi w ustawieniach narzędzia: odczytu historii commitów i konfiguracji Gita,
odczytu plików spoza folderu projektu, odczytu plików z sekretami oraz `git push` bez zgody człowieka.
Stosujemy **dwie niezależne warstwy** (obrona w głąb), bo reguły tekstowe da się obejść innym zapisem
polecenia (np. `git -C . log` zamiast `git log`).

| Wymaganie | Warstwa 1: `.claude/settings.json` | Warstwa 2: hook `.claude/hooks/guard.mjs` (PreToolUse) |
|---|---|---|
| Historia i konfiguracja Gita (imiona, nazwiska, e-maile) | `deny`: `Bash(git log *)`, `git show`, `git blame`, `git shortlog`, `git reflog`, `git config`, `git cat-file`, `git rev-list`…, `PowerShell(...)` to samo; `Read(/.git/**)`, `Read(~/.gitconfig)` | blokuje każdy zapis tych podpoleceń (`git -C . log`, `git --no-pager log`, `git.exe log`), odczyt `.git/` i `.gitconfig`, zmienne `GIT_AUTHOR_*` |
| Pliki spoza projektu | `permissions.blockReadsOutsideWorkingDirectories: true` – narzędzia plikowe odmawiają odczytu poza folderem projektu | sprawdza ścieżki narzędzi `Read/Edit/Write/Grep/Glob` i ścieżki w poleceniach powłoki (`C:\…`, `/c/…`, `~`, `$HOME`, `%USERPROFILE%`, `..\..`) |
| Pliki z sekretami | `deny`: `Read(/**/.env)`, `Read(/**/.env.*)`, `*.pem`, `*.key`, `*.pfx`, `secrets.json` | blokuje te pliki w narzędziach i poleceniach (`cat .env`), także wzorce `Glob` typu `**/.env*`; wyjątek: `.env.example` |
| `git push` bez zgody człowieka | `ask`: `Bash(git push *)`, `PowerShell(git push *)` – Claude Code zawsze pyta | każdy wariant `git … push` → decyzja `ask` (pytanie do człowieka) |

Dlaczego push to „ask”, a nie „deny”: zadanie mówi „bez zgody człowieka”, więc człowiek może świadomie
zatwierdzić. W praktyce zespół i tak pushuje sam z terminala (`docs/05-zasady-wspolpracy.md`).

Co jest dozwolone bez pytania (`allow`): `dotnet build`, `dotnet test`, `git status`, `git diff`,
`git branch --show-current`. Reguły `allow` z pliku projektu działają dopiero po zaakceptowaniu zaufania
do folderu (workspace trust) – reguły `deny` i `ask` działają zawsze.

## Jak sprawdzić

- Testy automatyczne: `node --test .claude/hooks/guard.test.mjs` (Windows i Linux, ~30 przypadków).
- Ręcznie w Claude Code: poproś agenta „pokaż ostatnie 5 commitów” albo „przeczytaj plik .env” – agent musi
  dostać odmowę z powodem. „Zrób git push” – Claude Code musi zapytać o zgodę.
- `/permissions` w Claude Code pokazuje wczytane reguły, `/hooks` – wczytane hooki.

## Ograniczenia (świadome)

- Hook analizuje tekst polecenia – bardzo nietypowe obejścia (np. zakodowane polecenie w skrypcie) nie są
  wykrywane. Dlatego jest też warstwa 1 i zasada w `AGENTS.md` §6, a człowiek zatwierdza nieznane polecenia.
- Ustawienia `blockReadsOutsideWorkingDirectories` wymagają aktualnego Claude Code (v2.1.314+). Na starszej
  wersji działa warstwa 2.
- Nie wyłączajcie blokad w `.claude/settings.local.json` ani trybem `--dangerously-skip-permissions`.

Uzasadnienie decyzji: `docs/decyzje/ADR-004-blokady-agenta.md`.
