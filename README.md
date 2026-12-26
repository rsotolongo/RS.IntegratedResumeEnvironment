# RS Integrated Resume Environment

A Turbo Vision / Borland Pascal IDE style console port of [RS.InteractiveResume](../RS.InteractiveResume), built with [Terminal.Gui](https://github.com/gui-cs/Terminal.Gui) 2.6.0 on .NET 10.

The screen has a menu bar, an Explorer over the source of the author's applications, a read-only editor with syntax colours, a terminal that replays each application's recorded commands, and result screens (Business Card, Short Bio, Full Bio, Portfolio Landing) built from the live profile data.

## Run

```bash
dotnet run --project src/RS.IntegratedResumeEnvironment.Console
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

Image files (`.ico`, `.jpg`, `.jpeg`, `.png`, `.gif`, `.bmp`, `.webp`) open as ASCII art, rendered by [ProQualEx.TextUtils](https://github.com/rsotolongo/TextUtils) to the width of the editor; the light theme inverts it. Resizing or switching theme takes effect the next time the file is opened.

Terminal commands are only the recorded ones of the open application plus `help` and `clear`. When a command's `instructions` array contains `"showOutputDialog = true"`, the console opens a native result screen after replaying the recorded output. The console selects the screen by the enclosing `application` value. The application-level `outputDialog` string is preserved for the Vue app, where it supplies the component name and props.

To try it, open Business Card with `F3` and enter `npm run dev` in the terminal. The Business Card dialog opens after the last output line. The UI is in English. Short Bio and Full Bio offer a language selector inside their result dialogs when the application declares multiple languages.

Business Card offers JPG, PNG and VCF. Short Bio and Full Bio offer PDF, DOCX, JSON, Markdown and XML. Each dialog reads its download formats from `terminalCommands.json`. Files go to `~/Downloads` by default. Set `Downloads:Directory` in `appsettings.json` or set the `Downloads__Directory` environment variable to choose a different directory. Filenames follow the web app, for example `Ricardo-Sotolongo-business-card.png` and `Ricardo-Sotolongo-short-bio-en.pdf`. On Linux, image and PDF exports use system fonts through Fontconfig.

The status line shows `Live` when the data came from the APIs and `Offline (local data)` when it came from the local files.

## Android

`src/RS.IntegratedResumeEnvironment.Android` (Android 7.0, API 24, or later) runs the console's own screens: the same menu bar, panels, status line, dialogs, DevTools and themes, from the same code. It draws the character grid on a native view with the bundled Departure Mono font, locked to landscape, with at least 80x24 cells.

| Touch | Result |
|---|---|
| Tap, double tap | Mouse click, double click |
| Drag | Scroll |
| Long press, then drag | Select text; lifting the finger copies it |
| Side keys | Menu, Kbd, Esc, Tab, arrows, Enter, Run |
| Tap in the Terminal panel or on a text field | Opens the on-screen keyboard; the picture moves up so the field stays visible |
| Back | Closes the open menu or dialog; otherwise leaves the app |

With a hardware keyboard the console's keys work and the on-screen keyboard only opens from `Kbd`. Downloads open the Android share sheet, and tapping a URL inside a dialog opens the browser. It asks only for the Internet permission.

Prerequisites: the `maui-android` workload, the Android SDK (platform 36) and JDK 17 or 21.

```powershell
dotnet workload install maui-android
```

```powershell
dotnet build src/RS.IntegratedResumeEnvironment.Android -t:InstallAndroidDependencies -f net10.0-android -p:AndroidSdkDirectory="$env:LOCALAPPDATA\Android\Sdk" -p:AcceptAndroidSDKLicenses=True
```

With a device or emulator attached, build and run:

```powershell
dotnet build src/RS.IntegratedResumeEnvironment.Android -t:Run -f net10.0-android
```

If the build picks a newer JDK or cannot find the SDK, add `-p:JavaSdkDirectory=<jdk path>` and `-p:AndroidSdkDirectory=<sdk path>`.

### Signed APK

Create the keystore once, outside the repository; `keytool` (in the JDK `bin` folder) asks for its password. Keep a backup: updates must be signed with the same key.

```powershell
keytool -genkeypair -v -keystore "$HOME\keys\resume.keystore" -alias resume -keyalg RSA -keysize 4096 -validity 10000
```

Put the password in the `RESUME_KEY_PASS` environment variable of the session, then publish:

```powershell
dotnet publish src/RS.IntegratedResumeEnvironment.Android -c Release -f net10.0-android -p:AndroidPackageFormat=apk -p:AndroidKeyStore=true -p:AndroidSigningKeyStore="$HOME\keys\resume.keystore" -p:AndroidSigningKeyAlias=resume -p:AndroidSigningKeyPass=env:RESUME_KEY_PASS -p:AndroidSigningStorePass=env:RESUME_KEY_PASS
```

The APK is `bin/Release/net10.0-android/publish/Ricardo_Sotolongo_IRE.apk` under the Android project. Install it with `adb install -r <apk>`. Under the icon the app is `RS IRE`; Settings and the install screen show `Ricardo Sotolongo: Integrated Resume Environment (IRE)`.

Trimming and AOT are off because handlers, validators and JSON types are found by reflection. The data files are copied to app storage on the first start of each version, so raise `ApplicationVersion` when they change. The Android app reads the same `appsettings.json` as the console and logs to its private storage.

## Colours

Text reaches 4.5:1 and control symbols 3:1 in both themes (WCAG 2.2, 1.4.3 and 1.4.11), so a few VGA colours are replaced by lighter or darker ones. A terminal without true colour shows the nearest of its 16 colours, where those figures do not hold.

## Data: live first, local files as fallback

Each load tries the live API (5 second budget, one retry) and falls back to a JSON file in `data/`, which is copied beside the executable:

| File                                                 | Source                                                  |
| ---------------------------------------------------- | ------------------------------------------------------- |
| `contentResponse.json`                               | `GET /v1/content` (application source trees)            |
| `profileResponse.en.json`, `profileResponse.es.json` | `GET /v1/profile/rsotolongo?locale=en\|es`              |
| `repositoriesResponse.json`                          | `GET /v1/repositories/rsotolongo`                       |
| `terminalCommands.json`                              | Local conversion of the web app's `terminalCommands.js` |

The API origins are in `src/RS.IntegratedResumeEnvironment.Console/appsettings.json` (`Api` section) and are the production ones of the web app. `contentResponse.json` was converted from `contentResponse.js` of the web app because the content API answered HTTP 502 when the data was prepared. To refresh a file, save the endpoint's JSON over it (for example `curl -o data/profileResponse.en.json "https://linkedin-profile-aymg466r6q-uc.a.run.app/v1/profile/rsotolongo?locale=en"`).

The `sync-resume-data` skill automates regenerating these files from the web app's JS data modules (`.claude/skills/`; exposed to Codex through `.agents/skills/sync-resume-data/`): ask the agent to "sync the resume data" or run `node .claude/skills/sync-resume-data/scripts/sync.mjs`.

Logs are written to `logs/` beside the executable and never to the console.

## Architecture

```text
Domain          no references: Result/Error, content tree, profile, scripts, source interfaces
Infrastructure  -> Domain: live-then-local sources (IHttpClientFactory + standard resilience), JSON parsers
Application     -> Domain, Infrastructure: mediator (ICommand/IQuery, handlers, logging + validation
                   behaviors), use cases, indenters, exporters, text renderers and syntax highlighter
Tui             -> Application: the Terminal.Gui views and dialogs, shared by both front ends, and the
                   hosted terminal that runs them for a host that draws the cells itself
Console         -> Tui: the executable and its settings
Android         -> Tui, Infrastructure: draws the grid, reads touches and keys, share sheet and links
```

Terminal.Gui accepts a screen that is not a console only through a non-public constructor (`Tui/Hosting/HostedApplication.cs`). The version is pinned, and `HostedTerminalTests` fail if an upgrade removes it.

Reads go through queries (`GetApplicationsQuery`, `GetFileTextQuery`, `GetBioQuery`, `GetBusinessCardQuery`, `GetPortfolioQuery`, `GetRunCommandQuery`) and actions through commands (`ExecuteTerminalCommandCommand`, `ExportBioCommand`), dispatched by an own scoped `ISender`. Pipeline order: logging, then validation.

## Build and test

Building or testing the whole solution includes the Android project, so it needs the Android prerequisites above.

```bash
dotnet build RS.IntegratedResumeEnvironment.slnx -c Release   # warnings are errors
dotnet test RS.IntegratedResumeEnvironment.slnx
dotnet format RS.IntegratedResumeEnvironment.slnx --verify-no-changes
```

The root `.editorconfig` sets every analyzer diagnostic to error. `global.json` pins .NET SDK 10.0.405.

`.github/workflows/ci.yml` runs on pull requests and on pushes to `main`. Its `checks` job runs `dotnet format whitespace --verify-no-changes` and the tests of every project except the Android one (the full `dotnet format` check is not used because it reports `JSON002` in `ToolClientTests.cs`). The `console` job publishes the Linux and Windows single files and starts the Linux one. The `android` job installs the `maui-android` workload and builds the app.

## Releases

`.github/workflows/release.yml` publishes the console application as self-contained single files, `RS_IRE.bin` (Linux x64) and `RS_IRE.exe` (Windows x64), with a `SHA256SUMS.txt`. Pushing a tag that starts with `v` creates a GitHub release with those files attached, using the tag without the `v` as the version:

```bash
git tag v1.0.0
git push origin v1.0.0
```

Running the workflow by hand (`workflow_dispatch`) builds the same files as a `RS_IRE` workflow artifact and creates no release. The files bundle the .NET runtime, the native libraries, `appsettings.json` and the `data` folder, and unpack to a per-user cache on first start. On Linux the image and PDF exports still need Fontconfig fonts on the host.

## Known limits

- DevTools (`./DevTools`) opens a Tools dialog with Skill Summarize and Experience Compare. Both call live services (the `Api` settings `SkillsCatalogBaseAddress`, `SkillsSummarizerBaseAddress`, `ExperienceComparerBaseAddress`) and have no local fallback: when a service fails the dialog shows the error and the web app's precomputed example. The job description is a single line, and the summarizer and comparer wait up to 45 seconds.
- The Pascal indenter is a simplified begin/end/try/case/repeat approximation of the web app's, and the indentation rebuilding in general is best effort because the content API trims lines.
- Bio downloads use the console bio document.
- The Portfolio Landing result screen does not show the screenshots, only the repository names and URLs.
- Local data is read only when the live call fails, so startup waits for the live attempt (up to the 5 second budget) before the Explorer list is ready.
- Android: TalkBack reads the text of the screen, not buttons or other controls, and does not announce new terminal lines.
- Android: landscape only, and rows are about 16 dp high, below the usual touch target size; the side keys give large buttons to move and activate.
- Android: if a rebuilt app crashes at start with `UnsatisfiedLinkError`, delete the project's `bin` and `obj` folders and publish again.
