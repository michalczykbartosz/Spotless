// Testy hooków ciągłości pracy (session-start.mjs, stop-check.mjs).
// Uruchomienie: node --test .claude/hooks/session-start.test.mjs
// Każdy test tworzy tymczasowe repozytorium Gita, więc nie dotyka prawdziwego projektu.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { buildContext, stateFileName } from './session-start.mjs';
import { checkState } from './stop-check.mjs';

function tempRepo(branch) {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'spotless-hook-'));
  const run = (...args) => execFileSync('git', args, { cwd: dir, stdio: 'ignore' });
  run('init', '-q', '-b', branch);
  fs.mkdirSync(path.join(dir, 'docs', 'agent', 'stan'), { recursive: true });
  return dir;
}

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

test('nazwa pliku stanu wynika z nazwy gałęzi', () => {
  assert.equal(stateFileName('adrian'), 'adrian.md');
  assert.equal(stateFileName('feature/Uprawnienia-Szlaban'), 'feature-uprawnienia-szlaban.md');
  assert.equal(stateFileName(''), 'bez-galezi.md');
});

test('SessionStart wkleja plik stanu bieżącej gałęzi', () => {
  const dir = tempRepo('adrian');
  fs.writeFileSync(path.join(dir, 'docs/agent/stan/adrian.md'), '## Następny krok\nDodać test kaucji 200 zł.\n');
  fs.writeFileSync(path.join(dir, 'docs/agent/stan/wiktor.md'), 'CUDZY STAN');
  const ctx = buildContext(dir, 'clear');
  assert.match(ctx, /Gałąź: `adrian`/);
  assert.match(ctx, /Dodać test kaucji 200 zł/);
  assert.doesNotMatch(ctx, /CUDZY STAN/);
  assert.match(ctx, /zdarzenie: clear/);
});

test('SessionStart każe utworzyć plik stanu, gdy go brak', () => {
  const dir = tempRepo('oskar');
  const ctx = buildContext(dir, 'startup');
  assert.match(ctx, /nie istnieje/);
  assert.match(ctx, /_SZABLON\.md/);
});

test('Stop przepuszcza, gdy nic nie zmieniono', () => {
  const dir = tempRepo('wiktor');
  assert.equal(checkState(dir), null);
});

test('Stop blokuje, gdy zmieniono plik, a stanu nie zaktualizowano', async () => {
  const dir = tempRepo('wiktor');
  fs.writeFileSync(path.join(dir, 'docs/agent/stan/wiktor.md'), 'stan');
  await sleep(2600);
  fs.writeFileSync(path.join(dir, 'Nowy.cs'), 'class Nowy {}');
  assert.match(checkState(dir) ?? '', /Zaktualizuj/);
});

test('Stop przepuszcza po aktualizacji pliku stanu', async () => {
  const dir = tempRepo('wiktor');
  fs.writeFileSync(path.join(dir, 'Nowy.cs'), 'class Nowy {}');
  await sleep(50);
  fs.writeFileSync(path.join(dir, 'docs/agent/stan/wiktor.md'), 'stan po zmianie');
  assert.equal(checkState(dir), null);
});

test('Stop blokuje, gdy są zmiany, a pliku stanu nie ma', () => {
  const dir = tempRepo('mateusz');
  fs.writeFileSync(path.join(dir, 'Nowy.cs'), 'class Nowy {}');
  assert.match(checkState(dir) ?? '', /nie istnieje/);
});
