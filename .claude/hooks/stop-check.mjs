#!/usr/bin/env node
// Hook Stop (Claude Code): zanim agent zakończy odpowiedź, sprawdza, czy po zmianach w repozytorium
// zaktualizował plik stanu pracy bieżącej gałęzi. Jeśli nie – prosi go o to (decision: block), żeby kolejna
// sesja (nowe okno, restart, /clear, pełny kontekst) mogła kontynuować pracę.
// Opis: docs/agent/CIAGLOSC.md. Autor: Wiktor.

import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { stateFilePath } from './session-start.mjs';

const TOLERANCE_MS = 2000;

function git(args, cwd) {
  try {
    return execFileSync('git', args, { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] });
  } catch {
    return '';
  }
}

/** Zwraca powód blokady albo null, gdy plik stanu jest aktualny. */
export function checkState(projectDir) {
  const branch = git(['branch', '--show-current'], projectDir).trim() || 'bez-galezi';
  const stateFile = stateFilePath(projectDir, branch);
  const rel = path.relative(projectDir, stateFile).replace(/\\/g, '/');

  const changed = git(['status', '--porcelain', '--untracked-files=all'], projectDir)
    .split('\n')
    .filter(Boolean)
    .map((l) => l.slice(3).replace(/^"|"$/g, '').split(' -> ').pop())
    .filter((f) => path.resolve(projectDir, f) !== path.resolve(stateFile));

  if (changed.length === 0) return null; // nic nie zmieniono – nie ma czego zapisywać

  if (!fs.existsSync(stateFile)) {
    return `W repozytorium są zmiany (${changed.length} plików), a plik stanu \`${rel}\` nie istnieje. ` +
      'Utwórz go z szablonu docs/agent/stan/_SZABLON.md i opisz: zrobione, w toku, następny krok.';
  }

  const stateTime = fs.statSync(stateFile).mtimeMs;
  let newest = 0;
  let newestFile = '';
  for (const f of changed) {
    const abs = path.resolve(projectDir, f);
    if (!fs.existsSync(abs)) continue; // plik usunięty
    const t = fs.statSync(abs).mtimeMs;
    if (t > newest) { newest = t; newestFile = f; }
  }
  if (newest > stateTime + TOLERANCE_MS) {
    return `Plik \`${newestFile}\` zmieniono po ostatniej aktualizacji pliku stanu \`${rel}\`. ` +
      'Zaktualizuj sekcje „Zrobione”, „W toku” i „Następny krok” (oraz datę), a potem zakończ odpowiedź.';
  }
  return null;
}

async function readStdin() {
  const chunks = [];
  for await (const chunk of process.stdin) chunks.push(chunk);
  return Buffer.concat(chunks).toString('utf8');
}

async function main() {
  let input = {};
  try {
    input = JSON.parse((await readStdin()) || '{}');
  } catch { /* brak danych – sprawdzamy mimo to */ }
  // Zabezpieczenie przed pętlą: jeśli agent już raz został zatrzymany przez ten hook, przepuszczamy.
  if (input.stop_hook_active) process.exit(0);

  const projectDir = process.env.CLAUDE_PROJECT_DIR || input.cwd || process.cwd();
  const reason = checkState(projectDir);
  if (reason) process.stdout.write(JSON.stringify({ decision: 'block', reason }));
  process.exit(0);
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  main();
}
