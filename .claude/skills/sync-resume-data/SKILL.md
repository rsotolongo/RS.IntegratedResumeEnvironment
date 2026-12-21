---
name: sync-resume-data
description: Regenerate the data/*.json files from the JS data modules in the sibling RS.InteractiveResume repo. Use when asked to update, refresh or sync contentResponse, profileResponse (en/es), repositoriesResponse or terminalCommands JSON from their JS origins.
---

# Sync resume data JSON from JS origins

Origin repo defaults to `../RS.InteractiveResume` (note the spelling; requests have said `Intearctive`). Pass another root as the first argument if it moves.

| Target (`data/`) | Origin (in origin repo) | JS variable | Format |
|---|---|---|---|
| `contentResponse.json` | `src/data/contentResponse.js` | `contentResponse` | compact |
| `profileResponse.en.json` | `vendor/RS.ResumeApps/BusinessCard/data/profileResponse.en.js` | `profileResponse` | compact |
| `profileResponse.es.json` | `vendor/RS.ResumeApps/BusinessCard/data/profileResponse.es.js` | `profileResponse` | compact |
| `repositoriesResponse.json` | `vendor/RS.ResumeApps/PortfolioLanding/data/repositoriesResponse.js` | `repositoriesResponse` | compact |
| `terminalCommands.json` | `src/data/terminalCommands.js` | `terminalCommands` | 2-space indent + trailing LF |

## Steps

1. Run from the repo root:
   ```bash
   node .claude/skills/sync-resume-data/scripts/sync.mjs
   ```
   The script evaluates each JS file in an isolated `vm` context, serializes the declared variable, validates the JSON and writes it only when the content changed.
2. If a requested origin path does not exist, the script reports `MISSING origin`. Look for the real file (`find <origin> -name '<name>*.js'`) and update the table and the `mappings` array together; do not guess a different file silently.
3. Report which files were `updated` vs `unchanged`, and flag content that looks environment-specific (for example `repositoriesResponse.js` screenshot URLs pointing at `localhost`).
4. Do not commit; leave changes for manual review.

## Adding a mapping

Add a row to the table and an entry to `mappings` in `scripts/sync.mjs` (`indent: 2, trailingNewline: true` for pretty-printed files).
