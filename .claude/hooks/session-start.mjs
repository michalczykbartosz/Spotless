#!/usr/bin/env node
// Hook SessionStart (Claude Code): na starcie sesji, po /clear, po wznowieniu i po kompaktowaniu kontekstu
// wkleja agentowi plik stanu pracy bieżącej gałęzi (docs/agent/stan/<gałąź>.md) oraz listę niezacommitowanych
// zmian. Dzięki temu agent zna stan pracy od pierwszej wiadomości – bez historii rozmowy i bez przypominania.
// Opis: docs/agent/CIAGLOSC.md, decyzja: docs/decyzje/ADR-005-ciaglosc-pracy.md.
// Autor: Wiktor.

import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';

export const STATE_DIR = path.join('docs', 'agent', 'stan');
export const TEMPLATE = path.join(STATE_DIR, '_SZABLON.md');
const MAX_CHARS = 9000; // Claude Code przyjmuje do 10 000 znaków kontekstu z hooka

function git(args, cwd) {
  try {
    return execFileSync('git', args, { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim();
  } catch {
    return '';
  }
}

/** Nazwa gałęzi → nazwa pliku stanu (np. feature/uprawnienia → feature-uprawnienia). */
export function stateFileName(branch) {
  const safe = (branch || 'bez-galezi').toLowerCase().replace(/[^a-z0-9._-]+/g, '-').replace(/^-+|-+$/g, '');
  return `${safe || 'bez-galezi'}.md`;
}

export function stateFilePath(projectDir, branch) {
  return path.join(projectDir, STATE_DIR, stateFileName(branch));
}

/** Buduje tekst wklejany agentowi na starcie sesji. */
export function buildContext(projectDir, source = 'startup') {
  const branch = git(['branch', '--show-current'], projectDir) || 'bez-galezi';
  const file = stateFilePath(projectDir, branch);
  const rel = path.relative(projectDir, file).replace(/\\/g, '/');
  const status = git(['status', '--short', '--untracked-files=all'], projectDir)
    .split('\n').filter(Boolean);

  const lines = [];
  lines.push(`# Stan pracy (hook SessionStart, zdarzenie: ${source})`);
  lines.push(`Gałąź: \`${branch}\`. Plik stanu: \`${rel}\`.`);
  lines.push('');

  if (fs.existsSync(file)) {
    let content = fs.readFileSync(file, 'utf8');
    if (content.length > MAX_CHARS) {
      content = `${content.slice(0, MAX_CHARS)}\n\n[…plik stanu jest za długi – przeczytaj resztę narzędziem Read i skróć sekcję „Zrobione”]`;
    }
    lines.push('Poniżej aktualny plik stanu. Kontynuuj od sekcji „Następny krok” bez pytania użytkownika,');
    lines.push('co było robione. Po każdym zakończonym kroku aktualizuj ten plik.');
    lines.push('');
    lines.push('--- POCZĄTEK PLIKU STANU ---');
    lines.push(content.trim());
    lines.push('--- KONIEC PLIKU STANU ---');
  } else {
    lines.push(`Plik stanu dla tej gałęzi jeszcze nie istnieje. Zanim zaczniesz pracę, utwórz \`${rel}\``);
    lines.push(`na podstawie szablonu \`${TEMPLATE.replace(/\\/g, '/')}\` i zapisz w nim zadanie od użytkownika.`);
  }

  lines.push('');
  if (status.length) {
    lines.push(`Niezacommitowane zmiany w repozytorium (${status.length}):`);
    lines.push(...status.slice(0, 30).map((s) => `  ${s}`));
    if (status.length > 30) lines.push(`  … i ${status.length - 30} więcej`);
  } else {
    lines.push('Brak niezacommitowanych zmian.');
  }
  lines.push('');
  lines.push('Przypomnienie: nie czytaj historii Gita, plików spoza projektu ani sekretów; nie rób git push (AGENTS.md §6).');
  return lines.join('\n');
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
  } catch { /* brak danych wejściowych – działamy z domyślnymi */ }
  const projectDir = process.env.CLAUDE_PROJECT_DIR || input.cwd || process.cwd();
  const context = buildContext(projectDir, input.source || 'startup');
  process.stdout.write(JSON.stringify({
    hookSpecificOutput: { hookEventName: 'SessionStart', additionalContext: context },
  }));
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  main();
}
