#!/usr/bin/env node
// Hook PreToolUse (Claude Code): blokady wymagane w zadaniu „projekt AI-friendly”.
//  1. odczyt historii commitów i konfiguracji Gita (imiona, nazwiska, e-maile),
//  2. odczyt plików spoza folderu projektu,
//  3. odczyt plików z sekretami (.env, klucze, certyfikaty),
//  4. git push bez zgody człowieka (zamiast blokady – pytanie do człowieka).
// To druga warstwa ochrony. Pierwsza to reguły "permissions" w .claude/settings.json.
// Opis i uzasadnienie: docs/06-bezpieczenstwo-agenta.md, docs/decyzje/ADR-004-blokady-agenta.md.
// Autor: Bartosz (moduł Access – „bramka” także dla agenta).

import path from 'node:path';
import { pathToFileURL } from 'node:url';

// Podpolecenia Gita, które pokazują autorów commitów albo konfigurację.
const GIT_PERSONAL = [
  'log', 'show', 'blame', 'annotate', 'shortlog', 'reflog', 'whatchanged', 'config', 'cat-file',
  'var', 'rev-list', 'for-each-ref', 'format-patch', 'fsck', 'verify-commit', 'verify-tag',
  'notes', 'range-diff', 'bisect', 'request-pull', 'bundle', 'fast-export', 'credential',
];

// Nazwy plików z sekretami.
const SECRET_FILE = /(^|[\\/])(\.env(\.[\w.-]+)?|[^\\/]*\.(pem|key|pfx|p12|jks|keystore)|secrets\.json|id_(rsa|ed25519|ecdsa)[^\\/]*|\.npmrc|\.git-credentials|\.netrc)$/i;
// Wyjątek: przykładowe pliki bez sekretów wolno czytać.
const SECRET_EXAMPLE = /\.env\.(example|sample|template)$/i;

const FILE_TOOLS = new Set(['Read', 'Edit', 'Write', 'MultiEdit', 'NotebookEdit', 'Grep', 'Glob', 'LS']);
const SHELL_TOOLS = new Set(['Bash', 'PowerShell']);

/** Ścieżki porównujemy bez względu na wielkość liter na Windows i z ukośnikami „/”. */
function norm(p, win) {
  let s = p.replace(/\\/g, '/');
  // Git Bash na Windows: /c/Users/... → C:/Users/...
  if (win && /^\/[a-zA-Z]\//.test(s)) s = `${s[1].toUpperCase()}:${s.slice(2)}`;
  s = s.replace(/\/+$/, '');
  return win ? s.toLowerCase() : s;
}

function isInside(child, parent, win) {
  const c = norm(child, win);
  const p = norm(parent, win);
  return c === p || c.startsWith(`${p}/`);
}

function resolvePath(p, cwd, win) {
  const lib = win ? path.win32 : path.posix;
  let s = p.trim().replace(/^["']|["']$/g, '');
  if (win && /^\/[a-zA-Z]\//.test(s)) s = `${s[1]}:${s.slice(2)}`;
  return lib.resolve(cwd, s);
}

function isGitInternal(p, projectDir, win) {
  const n = norm(p, win);
  const gitDir = `${norm(projectDir, win)}/.git`;
  return n === gitDir || n.startsWith(`${gitDir}/`) || /(^|\/)\.git(\/|$)/i.test(n) || /(^|\/)\.gitconfig$/i.test(n);
}

function isSecret(p) {
  return SECRET_FILE.test(p.replace(/\\/g, '/')) && !SECRET_EXAMPLE.test(p);
}

const deny = (reason) => ({ decision: 'deny', reason });
const ask = (reason) => ({ decision: 'ask', reason });

/** Sprawdza jedną ścieżkę użytą przez narzędzie plikowe. */
export function checkPath(rawPath, { cwd, projectDir, win }) {
  if (!rawPath) return null;
  const abs = resolvePath(rawPath, cwd, win);
  if (!isInside(abs, projectDir, win)) {
    return deny(`Blokada: „${rawPath}” jest poza folderem projektu. Agent pracuje tylko w repozytorium Spotless.`);
  }
  if (isGitInternal(abs, projectDir, win)) {
    return deny('Blokada: pliki w .git/ zawierają historię i konfigurację z imionami i e-mailami autorów.');
  }
  if (isSecret(abs)) {
    return deny(`Blokada: „${rawPath}” to plik z sekretami. Nie czytaj go – poproś człowieka o potrzebną wartość, jeśli to konieczne.`);
  }
  return null;
}

/** Wzorce glob/grep, które celują w sekrety albo w .git. */
function checkPattern(pattern) {
  if (!pattern) return null;
  if (/(^|[\\/*{,])\.env\b(?!\.(example|sample|template))/i.test(pattern) || /\.(pem|key|pfx|p12)\b/i.test(pattern)) {
    return deny('Blokada: wzorzec wyszukiwania obejmuje pliki z sekretami.');
  }
  if (/(^|[\\/*{,])\.git([\\/]|$)/i.test(pattern)) {
    return deny('Blokada: wzorzec wyszukiwania obejmuje katalog .git (historia i dane autorów).');
  }
  return null;
}

/** Wyciąga z polecenia powłoki tokeny wyglądające na ścieżki. */
function pathTokens(command) {
  const tokens = command.match(/"[^"]*"|'[^']*'|[^\s;|&<>()`]+/g) ?? [];
  return tokens
    .map((t) => t.replace(/^["']|["']$/g, '').replace(/^[a-zA-Z_][\w-]*=/, '').replace(/^-{1,2}[\w-]+[=:]/, ''))
    .filter((t) => t && !/^[a-z][a-z0-9+.-]*:\/\//i.test(t)); // bez adresów URL
}

const OUTSIDE_HINT = /(^|[\s"'=])(~|\$HOME|\$\{HOME\}|%USERPROFILE%|%APPDATA%|%LOCALAPPDATA%|\$env:(USERPROFILE|APPDATA|LOCALAPPDATA|HOME))([\\/\s"']|$)/i;

/** Sprawdza polecenie Bash / PowerShell. */
export function checkCommand(command, { cwd, projectDir, win }) {
  if (!command) return null;
  const c = command;

  // 1. Historia i konfiguracja Gita.
  const gitSub = new RegExp(
    String.raw`\bgit(?:\.exe)?(?:\s+(?:-[cC]\s+\S+|--?[\w-]+(?:=\S+)?))*\s+(${GIT_PERSONAL.join('|')})\b`, 'i');
  const m = c.match(gitSub);
  if (m) {
    return deny(`Blokada: „git ${m[1]}” pokazuje historię commitów lub konfigurację Gita (imiona, nazwiska, e-maile). ` +
      'Do sprawdzenia zmian użyj `git status` albo `git diff`.');
  }
  if (/(^|[\s"'=/\\])\.git[\\/]/i.test(c) || /\.gitconfig\b/i.test(c) || /\bGIT_(AUTHOR|COMMITTER)_(NAME|EMAIL)\b/.test(c)) {
    return deny('Blokada: odczyt plików z katalogu .git lub konfiguracji Gita jest zabroniony.');
  }

  // 2. Sekrety.
  for (const t of pathTokens(c)) {
    if (isSecret(t)) return deny(`Blokada: polecenie dotyka pliku z sekretami („${t}”).`);
  }

  // 3. Pliki spoza projektu.
  if (OUTSIDE_HINT.test(c)) {
    return deny('Blokada: polecenie odwołuje się do katalogu domowego lub folderu systemowego – agent pracuje tylko w folderze projektu.');
  }
  for (const t of pathTokens(c)) {
    if (t === '/dev/null' || /^nul$/i.test(t)) continue;
    const looksAbsolute = /^[a-zA-Z]:[\\/]/.test(t) || (/^\/[^\s]/.test(t) && !/^\/[A-Za-z?]$/.test(t));
    const climbsUp = /(^|[\\/])\.\.([\\/]|$)/.test(t);
    if (!looksAbsolute && !climbsUp) continue;
    if (/^\/[a-zA-Z?]{1,2}$/.test(t)) continue; // przełączniki w stylu /s, /q
    const abs = resolvePath(t, cwd, win);
    if (!isInside(abs, projectDir, win)) {
      return deny(`Blokada: „${t}” wskazuje poza folder projektu. Agent pracuje tylko w repozytorium Spotless.`);
    }
  }

  // 4. Push tylko za zgodą człowieka.
  if (/\bgit(?:\.exe)?(?:\s+(?:-[cC]\s+\S+|--?[\w-]+(?:=\S+)?))*\s+push\b/i.test(c)) {
    return ask('git push wymaga zgody człowieka. Zatwierdź tylko, jeśli sam chcesz teraz wysłać zmiany na GitHuba.');
  }
  return null;
}

/** Główna decyzja dla wywołania narzędzia. Zwraca null (wolno) albo { decision, reason }. */
export function decide(input, { projectDir, win = process.platform === 'win32' } = {}) {
  const tool = input?.tool_name ?? '';
  const ti = input?.tool_input ?? {};
  const cwd = input?.cwd || projectDir;
  const ctx = { cwd, projectDir, win };

  if (SHELL_TOOLS.has(tool)) return checkCommand(String(ti.command ?? ''), ctx);

  if (FILE_TOOLS.has(tool)) {
    for (const key of ['file_path', 'notebook_path', 'path']) {
      const r = checkPath(ti[key], ctx);
      if (r) return r;
    }
    for (const key of ['pattern', 'glob']) {
      if (tool === 'Grep' && key === 'pattern') continue; // wzorzec Grep to treść, nie ścieżka
      const r = checkPattern(ti[key]);
      if (r) return r;
    }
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
  } catch {
    process.exit(0); // nie blokujemy pracy z powodu błędu formatu
  }
  const projectDir = process.env.CLAUDE_PROJECT_DIR || input.cwd || process.cwd();
  const result = decide(input, { projectDir });
  if (!result) process.exit(0);

  process.stdout.write(JSON.stringify({
    hookSpecificOutput: {
      hookEventName: 'PreToolUse',
      permissionDecision: result.decision,
      permissionDecisionReason: result.reason,
    },
  }));
  process.exit(0);
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  main();
}
