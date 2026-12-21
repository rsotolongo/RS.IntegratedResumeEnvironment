#!/usr/bin/env node
import { readFileSync, writeFileSync, existsSync } from 'node:fs';
import { resolve, dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import vm from 'node:vm';

const here = dirname(fileURLToPath(import.meta.url));
const repoRoot = resolve(here, '../../../..');
const originRoot = resolve(process.argv[2] ?? join(repoRoot, '../RS.InteractiveResume'));
const apps = join(originRoot, 'vendor/RS.ResumeApps');

const mappings = [
  { target: 'contentResponse.json', origin: 'src/data/contentResponse.js', variable: 'contentResponse', indent: 0 },
  { target: 'profileResponse.en.json', origin: join(apps, 'BusinessCard/data/profileResponse.en.js'), variable: 'profileResponse', indent: 0 },
  { target: 'profileResponse.es.json', origin: join(apps, 'BusinessCard/data/profileResponse.es.js'), variable: 'profileResponse', indent: 0 },
  { target: 'repositoriesResponse.json', origin: join(apps, 'PortfolioLanding/data/repositoriesResponse.js'), variable: 'repositoriesResponse', indent: 0 },
  { target: 'terminalCommands.json', origin: 'src/data/terminalCommands.js', variable: 'terminalCommands', indent: 2, trailingNewline: true },
];

let failures = 0;
for (const m of mappings) {
  const originPath = resolve(originRoot, m.origin);
  const targetPath = join(repoRoot, 'data', m.target);
  if (!existsSync(originPath)) {
    console.error(`MISSING origin: ${originPath}`);
    failures++;
    continue;
  }
  const source = readFileSync(originPath, 'utf8');
  const sandbox = vm.createContext({});
  const value = vm.runInContext(`${source}\n;${m.variable}`, sandbox);
  const json = JSON.stringify(value, null, m.indent || undefined) + (m.trailingNewline ? '\n' : '');
  const before = existsSync(targetPath) ? readFileSync(targetPath, 'utf8') : null;
  JSON.parse(json);
  if (before === json) {
    console.log(`unchanged  ${m.target}`);
  } else {
    writeFileSync(targetPath, json);
    console.log(`updated    ${m.target}  (${before === null ? 'new' : before.length} -> ${json.length} chars)`);
  }
}
process.exit(failures === 0 ? 0 : 1);
