# RS Integrated Resume Environment

A Turbo Vision / Borland Pascal IDE style console port of [RS.InteractiveResume](../RS.InteractiveResume), built with [Terminal.Gui](https://github.com/gui-cs/Terminal.Gui) 2.6.0 on .NET 10.

The screen has a menu bar, an Explorer over the source of the author's applications, a read-only editor with syntax colours, a terminal that replays each application's recorded commands, and result screens (Business Card, Short Bio, Full Bio, Portfolio Landing) built from the live profile data.

## Run

```bash
dotnet run --project src/RS.IntegratedResumeEnvironment.Application
```

Use a terminal of at least 80x24 with a colour palette; a smaller one shows a warning.

| Key        | Action                                                    |
| ---------- | --------------------------------------------------------- |
| `F3`       | Open Folder: pick an application                          |
| `Ctrl+F9`  | Run: types the application's default command              |
| `F4`       | Focus the terminal input                                  |
| `F10`      | Open the menu bar                                         |
| `Tab` / `F6` | Move between Explorer, Editor and Terminal (`Shift` reverses); in dialogs, between the content and the buttons |
| `Left/Right` | Scroll sideways in the editor, terminal or dialogs      |
| `F1`       | About                                                     |
| `Alt+X`    | Exit                                                      |
| Mouse drag | Select text in the editor, terminal or dialogs; `Ctrl+C` copies it, `Ctrl+A` selects all |
| `Up/Down`  | Terminal command history; scroll in the editor or dialogs |
| `Tab`      | Complete a terminal command                               |

Terminal commands are only the recorded ones of the open application plus `help` and `clear`. A command flagged in the data (for example `npm run dev` in Business Card, Short Bio, Full Bio and Portfolio Landing) opens its result screen when its output finishes. The Short Bio and Full Bio screens have JSON, Markdown and XML download buttons that write to the current directory (`bio-short-en.json`, ...). The Language menu switches the profile between English and Spanish.

The status line shows `Live` when the data came from the APIs and `Offline (local data)` when it came from the local files.

## Data: live first, local files as fallback

Each load tries the live API (5 second budget, one retry) and falls back to a JSON file in `data/`, which is copied beside the executable:

| File                                | Source                                                              |
| ----------------------------------- | ------------------------------------------------------------------- |
| `content.json`                      | `GET /v1/content` (application source trees)                        |
| `profile.en.json`, `profile.es.json`| `GET /v1/profile/rsotolongo?locale=en\|es`                          |
| `repositories.json`                 | `GET /v1/repositories/rsotolongo`                                   |
| `commands.json`                     | No API exists: converted from `terminalCommands.js` of the web app  |

The API origins are in `src/RS.IntegratedResumeEnvironment.Application/appsettings.json` (`Api` section) and are the production ones of the web app. `content.json` was converted from `contentResponse.js` of the web app because the content API answered HTTP 502 when the data was prepared. To refresh a file, save the endpoint's JSON over it (for example `curl -o data/profile.en.json "https://linkedin-profile-aymg466r6q-uc.a.run.app/v1/profile/rsotolongo?locale=en"`).

Logs are written to `logs/` beside the executable and never to the console.

## Architecture

```text
Domain          no references: Result/Error, content tree, profile, scripts, source interfaces
Infrastructure  -> Domain: live-then-local sources (IHttpClientFactory + standard resilience), JSON parsers
Application     -> Domain, Infrastructure: the executable
                   mediator (ICommand/IQuery, handlers, logging + validation behaviors),
                   use cases, indenters, exporters, Terminal.Gui views and dialogs, composition root
```

Reads go through queries (`GetApplicationsQuery`, `GetFileTextQuery`, `GetBioQuery`, `GetBusinessCardQuery`, `GetPortfolioQuery`, `GetRunCommandQuery`) and actions through commands (`ExecuteTerminalCommandCommand`, `ExportBioCommand`), dispatched by an own scoped `ISender`. Pipeline order: logging, then validation.

## Build and test

```bash
dotnet build RS.IntegratedResumeEnvironment.slnx -c Release   # warnings are errors
dotnet test RS.IntegratedResumeEnvironment.slnx
dotnet format RS.IntegratedResumeEnvironment.slnx --verify-no-changes
```

The root `.editorconfig` sets every analyzer diagnostic to error. `global.json` pins .NET SDK 10.0.405.

## Known limits

- DevTools (SOAP catalog, summarizer, comparer) is not ported: its terminal script runs and then shows a "not available in the console yet" message.
- The Pascal indenter is a simplified begin/end/try/case/repeat approximation of the web app's, and the indentation rebuilding in general is best effort because the content API trims lines.
- Downloads are JSON, Markdown and XML only (no PDF, DOCX or PNG), and they contain the sections the screen shows rather than the web app's full-profile JSON and XML.
- Portfolio screenshots are not shown; only the repository names and URLs.
- Local data is read only when the live call fails, so startup waits for the live attempt (up to the 5 second budget) before the Explorer list is ready.
