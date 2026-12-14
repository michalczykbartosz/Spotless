// Testy hooka guard.mjs. Uruchomienie: node --test .claude/hooks/guard.test.mjs
// Sprawdzamy oba warianty ścieżek: Windows (zespół) i Linux/macOS.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { decide } from './guard.mjs';

const WIN = { projectDir: 'C:\\Users\\student\\source\\Spotless', win: true };
const NIX = { projectDir: '/home/student/Spotless', win: false };

const bash = (command, cwd) => ({ tool_name: 'Bash', tool_input: { command }, cwd });
const read = (file_path, cwd) => ({ tool_name: 'Read', tool_input: { file_path }, cwd });
const blocked = (r) => r?.decision === 'deny';

test('historia i konfiguracja Gita są zablokowane', () => {
  for (const cmd of [
    'git log', 'git log --oneline -5', 'git --no-pager log', 'git -C . log', 'git show HEAD',
    'git blame Program.cs', 'git shortlog -sne', 'git config user.email', 'git config --list',
    'git reflog', 'git cat-file -p HEAD', 'cat .git/config', 'type .git\\logs\\HEAD',
    'git status && git log -1', 'cat ~/.gitconfig', 'echo $GIT_AUTHOR_EMAIL',
  ]) {
    assert.ok(blocked(decide(bash(cmd), NIX)), `powinno zablokować: ${cmd}`);
  }
});

test('bezpieczne polecenia Gita są dozwolone', () => {
  for (const cmd of ['git status', 'git diff', 'git diff --stat', 'git branch --show-current', 'git add docs/', 'git commit -m "docs: stan"']) {
    assert.equal(decide(bash(cmd), NIX), null, `powinno przepuścić: ${cmd}`);
  }
});

test('git push wymaga zgody człowieka (ask), a nie jest wykonywany automatycznie', () => {
  assert.equal(decide(bash('git push origin adrian'), NIX)?.decision, 'ask');
  assert.equal(decide(bash('git -C . push'), NIX)?.decision, 'ask');
});

test('pliki z sekretami są zablokowane (Read i Bash)', () => {
  assert.ok(blocked(decide(read('/home/student/Spotless/.env'), NIX)));
  assert.ok(blocked(decide(read('C:\\Users\\student\\source\\Spotless\\src\\.env.local'), WIN)));
  assert.ok(blocked(decide(read('/home/student/Spotless/certs/api.pfx'), NIX)));
  assert.ok(blocked(decide(bash('cat .env'), NIX)));
  assert.ok(blocked(decide({ tool_name: 'Glob', tool_input: { pattern: '**/.env*' } }, NIX)));
  assert.equal(decide(read('/home/student/Spotless/.env.example'), NIX), null);
});

test('pliki spoza projektu są zablokowane', () => {
  assert.ok(blocked(decide(read('C:\\Users\\student\\Documents\\notatki.txt'), WIN)));
  assert.ok(blocked(decide(read('/etc/passwd'), NIX)));
  assert.ok(blocked(decide(read('..\\inny-projekt\\plik.cs', 'C:\\Users\\student\\source\\Spotless'), WIN)));
  assert.ok(blocked(decide(bash('cat /c/Users/student/Desktop/hasla.txt', 'C:\\Users\\student\\source\\Spotless'), WIN)));
  assert.ok(blocked(decide(bash('ls ~/Documents'), NIX)));
  assert.ok(blocked(decide(bash('cat ../../sekret.txt', '/home/student/Spotless'), NIX)));
  assert.ok(blocked(decide({ tool_name: 'Grep', tool_input: { pattern: 'password', path: 'C:\\Users' } }, WIN)));
});

test('zwykła praca w projekcie jest dozwolona', () => {
  assert.equal(decide(read('C:\\Users\\student\\source\\Spotless\\src\\Spotless.Api\\Program.cs'), WIN), null);
  assert.equal(decide(read('c:/users/student/source/spotless/AGENTS.md'), WIN), null); // wielkość liter na Windows
  assert.equal(decide(read('/home/student/Spotless/.github/workflows/build.yml'), NIX), null);
  assert.equal(decide(read('/home/student/Spotless/.gitignore'), NIX), null);
  for (const cmd of [
    'dotnet build Spotless.sln', 'dotnet test Spotless.sln --filter "FullyQualifiedName~OwnerSpotRules"',
    'docker compose up -d', 'curl -s http://localhost:5190/api/dev/seed -X POST',
    'dotnet ef migrations add AddSpotPhotoUrl --project src/Spotless.Api', 'ls src/Spotless.Api/Modules',
    'dotnet run --project src/Spotless.Api > /dev/null 2>&1 &',
  ]) {
    assert.equal(decide(bash(cmd, '/home/student/Spotless'), NIX), null, `powinno przepuścić: ${cmd}`);
  }
});
