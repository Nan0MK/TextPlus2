# TextPlus2 handoff

Read this before changing the app. `TextPlus2.md` is the product brief. Leave it unchanged. `README.md` is the GitHub page. Its screenshots in `docs/images/` were captured from the 26_1.0.0 Windows build. `csharp/README.md` is the short build note.

The C# app in `csharp/` is the product. The repo remote is `https://github.com/Nan0MK/TextPlus2.git` on `master`. The Odin bake-off is gone from the tree. Do not recreate `odin/`. `run-odin.ps1` is leftover. Leave it unless asked.

## Run and build

From the repo root, `run-csharp.ps1` runs `dotnet run --project csharp` and forwards arguments.

- A file argument opens that file. The tree root is the file's parent.
- A directory argument roots the tree there and does not open a document.
- No argument lists ready drives on Windows, or `/` on Linux. It does not always start at `C:\`.

```powershell
dotnet build csharp\TextPlus2.csproj --nologo
```

The last verified build was `csharp\bin\Debug\net10.0\TextPlus2.dll`, 0 warnings. If `TextPlus2.exe` is locked, build to another `-o` folder. Do not kill a TextPlus2 process you did not start.

`releases/` is gitignored. Do not commit it, and do not add a blanket `*.exe` or `*.dll` rule. The Windows executable is over GitHub's 100 MiB limit, so binaries go up as GitHub Release assets. How to build and publish is in the Releases section below.

The current release is `26_1.3.2`. File version `26.1.3.2`, product version `26_1.3.2`. It is published at `https://github.com/Nan0MK/TextPlus2/releases/tag/26_1.3.2` with assets `TextPlus2.msi` (17080320 bytes) and `TextPlus2` (105185094 bytes). The local drop is `releases/26_1.3.2/`. The Windows folder exe was started and showed `TextPlus2 - Untitled`, and the exe icon corner was transparent. The MSI was not installed. The Linux file is an ELF binary and was not run here. `26_1.3.0` remains published. `26_1.2.0` remains published. `26_1.1.0` remains published. `26_1.0.0` remains published as the older single-file `TextPlus2.exe` plus `TextPlus2`. `releases/26_1.3.1` remains on disk only and was not published. `releases/26_0.0.0` remains on disk only. That cut was built before the logo and was not published to GitHub.

Stay on Avalonia 11.3.22. Do not take Avalonia 12 or the AvaloniaEdit 12 packages. `Avalonia.AvaloniaEdit` 11.4.1, `AvaloniaEdit.TextMate` 11.4.1, and `TextMateSharp.Grammars` 2.0.2 are the editor stack. ChiselUI is `chiselui-avalonia/src/ChiselUI.Avalonia`, net8.0. The app is net10.0. A transitive NU1903 on Tmds.DBus.Protocol 0.21.2 is known.

## Releases

Do this only when the user asks. Building and publishing are separate. Never commit `releases/`.

A release name looks like `26_1.0.0`. The assembly version cannot contain `_`. `build-release.ps1` maps that name to `Version` `26.1.0` (a trailing `.0` is stripped), and to `AssemblyVersion` and `FileVersion` `26.1.0.0`. `InformationalVersion` stays `26_1.0.0`. For `26_1.0.1`, `Version`, `AssemblyVersion`, and `FileVersion` are `26.1.0.1`. The MSI version uses three fields because Windows Installer ignores a fourth. `26_1.0.0` is `26.1.0`, `26_1.0.1` is `26.1.1`, and `26_1.2.3` is `26.1.2003` (`patch * 1000 + revision`). The WiX upgrade code is `97472D53-11D1-46EA-B18B-402CCD3EE02C`. Do not change it.

### Make a local release

From the repo root:

```powershell
powershell -File build-release.ps1 -Version 26_1.0.0
```

With no `-Version`, the script rebuilds the `InformationalVersion` already in `csharp/TextPlus2.csproj`. Passing `-Version` updates the four version properties, then publishes into `releases/<version>/` and writes `NOTES.md`. That file lists only the features added in that version. It does not repeat features from older versions, and it does not mention features that are not in the app. Windows is a self-contained Native AOT folder, packaged as `TextPlus2.msi` with WiX 6.0.2 (`installer/TextPlus2.wixproj`). WiX 7 stops the build until someone accepts its maintenance-fee EULA. Stay on WiX 6 unless the user accepts that. The MSI installs for all users and adds a Start menu shortcut. Setup asks for a folder first. The default is Program Files\TextPlus2, and Browse can change it. Next opens the Open with page, which has Back. The chosen folder is written to HKLM `Software\Nan0MK\TextPlus2` value `InstallFolder`, and an upgrade starts there when that folder still exists. A command-line `INSTALLFOLDER` wins. A silent install with no `INSTALLFOLDER` uses the remembered folder, or Program Files\TextPlus2 when there is nothing to remember. Do not put a Value on the `INSTALLFOLDER` property. An empty property replaces the Program Files default. The remembered path is applied with `SetProperty` before `CostFinalize`, because after costing the default path is already set. Setup shows a checkbox, "Show TextPlus2 in Open with", checked by default. It registers TextPlus2 for text files and does not change the default app. Unchecking it, or a silent install with `OPENWITH=0`, skips that registry. The published `26_1.1.0` MSI does not have this checkbox. The published `26_1.2.0`, `26_1.3.0`, and `26_1.3.2` MSIs do. The published `26_1.2.0` MSI does not ask for a folder. The published `26_1.3.0` and `26_1.3.2` MSIs do. Linux stays a self-contained single file, `linux-x64/TextPlus2`. Re-running deletes only that version's `win-x64` folder, `linux-x64` folder, and `TextPlus2.msi`. Leave older release folders on disk.

The script checks the Windows file version and product version, checks that the MSI contains `TextPlus2.exe`, `libSkiaSharp.dll`, `libHarfBuzzSharp.dll`, `libonigwrap.dll`, `av_libglesv2.dll`, and `TextPlus2.toml`, and checks that the Linux file starts with ELF bytes `7F 45 4C 46` and that `TextPlus2.toml` sits beside both programs. It does not run the Linux binary and it does not install the MSI. After it exits 0, start `releases/<version>/win-x64/TextPlus2.exe`, confirm the window title is `TextPlus2 - <name>`, then stop only the process you started. Do not kill a TextPlus2 process you did not start. A transparent corner on the extracted exe icon means the logo is embedded. Installing the MSI writes to the chosen folder and needs an administrator. Do that only when the user asks.

The version edit in the csproj is source. Commit and push it only when the user asks, and do not include `releases/`.

### Publish a GitHub release

The source commit must already be on the remote. `publish-release.ps1` does not build, commit, or push. It stops if the working tree is dirty or `HEAD` is not `origin/<branch>`.

`gh` has to be logged in. If `gh auth status` fails, start `gh auth login --hostname github.com --git-protocol https --web --skip-ssh-key` and let the user finish the browser code. Do not invent a token. The CLI is installed with `winget install --id GitHub.cli`. This machine's copy is `C:\Program Files\GitHub CLI\gh.exe` when it is not on `PATH`.

```powershell
powershell -File publish-release.ps1 -Version 26_1.0.0
```

The script uploads `TextPlus2.msi` and `TextPlus2`. Those are the asset names. `26_1.0.0` was uploaded as `TextPlus2.exe` and `TextPlus2` before the installer existed. A `#label` suffix did not rename those assets. The upload can take 10 to 20 minutes. Wait for the URL. The script then checks that the release is not a draft and that both asset sizes match the local files.

If `gh` is killed while uploading, a draft can remain. Look with `gh release view <version>`. Do not start a second upload. Delete a draft only when the user agrees.

`26_1.0.0`, `26_1.1.0`, `26_1.2.0`, `26_1.3.0`, and `26_1.3.2` are already published. Do not publish any of them again.

## Where the code lives

- `csharp/MainWindow.axaml` — menu, file tree, editor.
- `csharp/MainWindow.axaml.cs` — document, save, find, zoom, theme, word wrap.
- `csharp/AppConfig.cs` and `csharp/TextPlus2.toml` — settings next to the executable.
- `csharp/MainWindow.FileTree.cs` — tree, Open Folder, follow, reveal.
- `csharp/MainWindow.Highlight.cs` — TextMate install, grammar, editor face and theme.
- `csharp/CaretMoves.cs` — Ctrl+arrow word and paragraph stops.
- `csharp/MarkdownLinks.cs` — markdown link spans and heading slugs.
- `csharp/MainWindow.Navigation.cs` — arrow-key tunnel.
- `csharp/MainWindow.Links.cs` — Ctrl+click, underline, and link status.
- `chiselui-avalonia/src/ChiselUI.Avalonia/Styles/Navigation.axaml` — menu, context, and flyout popup shadows.

`ChiselTheme` already includes Fluent. Do not add `FluentTheme` again. `UseChiselUI()` is called from `Program.cs`. Accent is `#2f6bd8`. `MainWindow` and the unsaved-changes dialog are `ChiselWindow`.

## What works

Checked on Windows after the menu, wrap, and folder work.

- New, Open, Save, Save As, Exit. Undo, redo, cut, copy, paste, select all. Find and Find Next (Ctrl+F, F3). There is no replace.
- Light/dark follows the OS at startup when `TextPlus2.toml` says `theme = "system"`. `light` or `dark` in that file is used instead. The menu-bar button and View → Switch theme call `ChiselTheme.ToggleTheme()` and write `light` or `dark`. The button label is the destination (`Light` while the theme is dark). Do not save the theme from `ActualThemeVariantChanged`. That event also runs at startup and would turn `system` into `light` or `dark`.
- Zoom is 50% to 300% in steps of 10, shown in the status bar, and saved in `TextPlus2.toml`. Ctrl+scroll, Ctrl+Plus, Ctrl+Minus, and Ctrl+0. Numpad and Shift+OemPlus are handled in `OnKeyDown` after `base.OnKeyDown`, and only when the event is not already handled.
- Line numbers are AvaloniaEdit's. Do not toggle `ShowLineNumbers` after load. That crashes (AvaloniaEdit issue 434).
- Syntax highlighting is TextMate, chosen from the extension. Unknown extensions stay plain (`.txt`, `.odin`). `.log` uses `text.log`. Markdown is the markdown grammar on the same editor, colored source, not a rendered preview. The user dropped a custom markdown view. The document text stays the source of truth for save, undo, and the dirty flag. In `.md`, `.markdown`, `.mdown`, and `.mkd`, links are underlined by `MarkdownLinkColorizer` after TextMate. Leave `EnableHyperlinks` false. AvaloniaEdit's link generator breaks word wrap and the caret. Ctrl+click follows a link. http, https, and mailto open with the shell. Other schemes, including `javascript:`, do not. `#heading` jumps in the current file. A path opens through the existing loader, and a directory becomes the tree root. `[[name]]`, `[[name.md]]`, and `[[name#heading]]` are links. The part after `|` is only the label. A target with no extension opens `name.md` beside the current file when that file exists. Hover puts the destination in the status bar and restores the previous message on leave. The hand cursor shows only while Ctrl is held.
- Arrow keys. Unmodified Left or Right with a selection jumps to that end and clears it. Ctrl+Left and Ctrl+Right stop at word edges, including camelCase, digit runs, and punctuation. Underscores are skipped like spaces. Ctrl+Up and Ctrl+Down move by paragraph. A blank line is whitespace only. Shift extends the selection. Alt+arrows stay AvaloniaEdit's rectangular selection, and plain Up and Down stay its visual-line movement. `TryArrowNavigation` runs on the key tunnel, only while the editor has focus, and it does not take Ctrl+Tab.
- The editor and line numbers default to static JetBrains Mono Medium (`csharp/Assets/Fonts/JetBrainsMono-Medium.ttf`, resource `EditorFont`, weight Medium) at 15px when zoom is 100%. View → Font also offers Cascadia Mono Regular (`CascadiaMono-Regular.ttf`, weight Normal; that family has no Medium file) and IBM Plex Mono Medium (`IBMPlexMono-Medium.ttf`, weight Medium). Each menu choice is one static file, and `FontWeight` matches that file so Avalonia does not synthesize a weight. The choice is saved in `TextPlus2.toml`. Window chrome stays Inter. Do not point the editor at `ChFontMono`. That file is a variable font, and Avalonia does not apply `FontWeight` to it. Do not ship the SemiBold file again.
- File tree on the left, Chisel `TreeView`, Inter, not the editor font. View → File Tree and Ctrl+B hide and show it. The choice is saved in `TextPlus2.toml`. It starts visible when `file_tree` is true. A single left click or Enter opens a file. A double-click expands a folder; the twisty still toggles. The same path does not reload, it selects the tab that already has it. Hidden and system files are skipped. There is no `..`. Folders load when expanded. A directory keeps one placeholder child so the twisty stays.
- File → Open Folder sets the tree root and does not change the document. The picker starts in the current folder. Once a folder is the root, opening a file in a subfolder keeps that root and expands ancestors to the file. View → Follow Open File is off unless `TextPlus2.toml` says otherwise. Turning it on makes Open, Save As, and opening from the tree retarget to that file's folder. The choice is saved. With no folder chosen yet, the first opened file still roots the tree at the file's parent. New keeps the current root. Save As of a new name relists only when follow is on or the tree has no folder yet. Same-folder save of an existing file does not rebuild the tree.
- View → Word Wrap is off unless `TextPlus2.toml` says otherwise. It sets `Editor.WordWrap` and saves the choice. AvaloniaEdit wraps by turning the horizontal scrollbar off.
- While one menu is open, moving onto another header opens that menu. Top-level popups use margin `40,0,40,62` and vertical offset `0`, so the card sits flush under the header and does not cover the bar. Submenu, context, and flyout popups keep margin `40,18,40,62` and the old offsets. Do not put the top margin back on top-level menus, and do not shrink `ChElev5`. The title buttons are the Chisel caption slabs: min `#ffee33`, max `#00ff99`, close `#ff0022`. A newer ChiselUI drop keeps those slabs. Put the popup margins and `FlyoutOffset` back if that drop removes them.
- The logo is `resources/TextPlus2Logo.ico` and `resources/TextPlus2Logo.png`. The png is transparent. The title bar shows it at 22px on the main window and the unsaved-changes dialog. The ico is the Windows executable icon and `Window.Icon`. The svg is the source drawing and is not loaded. `releases/26_1.0.0` includes the logo. `releases/26_0.0.0` was built before the logo, so that drop still has the default icon.
- More than one file stays open. The strip is a Chisel `TabControl` with class `doc`, above the one shared editor. Each tab keeps its own `TextDocument`, so undo and the caret stay with that file. New adds a tab. The first open replaces the blank tab; later opens add tabs. File → Open can pick several files. File → Close and Ctrl+W close the current tab. The × on the tab does the same. Ctrl+Tab and Ctrl+Shift+Tab switch tabs; that shortcut is handled on the tunnel because the editor otherwise takes Tab. Closing the last tab leaves a new blank tab. An untouched blank tab is not closed when it is the only one. A dirty tab asks before it closes. Closing the window asks once if any tab is dirty. Save As onto a path that another tab has closes that other tab, and asks first when that tab is dirty.

Theme, zoom, tree visibility, follow, word wrap, and the editor font are saved in `TextPlus2.toml` next to the executable. `dotnet run` reads the copy in the build output folder, because `Environment.ProcessPath` is `dotnet.exe` there. A published or installed program reads the copy beside `TextPlus2.exe` or the Linux `TextPlus2` binary. The file is written in place. Do not write a temporary file beside it. That fails when the folder is Program Files. The MSI installs `TextPlus2.toml` into the program folder, grants Users write access, and keeps the component permanent with `NeverOverwrite` so an upgrade does not replace a file the user has changed. Uninstall leaves that file. Missing keys keep the built-in defaults. A broken file is left as it is and the window uses the defaults.

## Do not start unless asked

Replace, LSP, a markdown preview, show-hidden, and a polish pass. The user left LSP out of `26_1.0.0` and called the app mostly complete. Still do not open a polish pass, replace, or a markdown preview on your own. The app logo is already applied. Do not add other icons unless asked.

Do not restyle the Chisel `TreeView`, and do not restyle `Navigation.axaml`, `Surfaces.axaml`, `Inputs.axaml`, or `ChiselTheme.axaml.cs` beyond the menu-shadow and top-level popup offsets already there.

## Regressions that already cost a session

- Dirty state is the window's `_dirty` flag, not `TextEditor.IsModified`. Undo does not clear it. Newlines are stored as `\n` and written with `Environment.NewLine` on Windows. After a load, a `ContextIdle` post keyed by `_documentGeneration` clears a false dirty flag when the normalized text still matches.
- `TextEditor.Text` resets the caret and clears the undo stack. AvaloniaEdit's search panel is uninstalled on load so Ctrl+F stays the window find bar. Find is ordinal and case-sensitive.
- `AfterModalAsync` must not call `EnableWindow` synchronously inside a `ShowDialog` `Closed` handler. Keep the background, `ContextIdle`, and +250ms restore. A synchronous restore leaves the window dead and Windows plays the error sound.
- Ctrl+B does not flip `IsChecked`. A pointer click flips it before `Click`. `FileTree_Click`, `FollowOpenFile_Click`, and `WordWrap_Click` toggle their own flag and then write `IsChecked`.
- Folder-label double-click needs the tunnel snapshot of `IsExpanded` plus the bubble handler with `handledEventsToo`. Do not open files from the tunnel handler. During the tunnel, `e.Source` is not the row.
- `Path.GetFullPath("C:")` is the current directory on drive C, not `C:\`. Compare directories with `DirectoryKey`, which appends a trailing separator. Skip `DriveType.Network` and `NoRootDirectory` before `IsReady`.
- Do not paint the TextMate editor background. The editor background stays transparent so the Chisel dish shows through. The caret uses `ChTextBrush`. Line numbers use `ChTextMutedBrush`.
- Link underlines are `MarkdownLinkColorizer`, added after `InstallTextMate`. Set `_linksDirty` on every editor text change, including a load where `_suppress` is true. Markdown only escapes punctuation, so `C:\notes\a.md` stays a path. Wiki links are one-line `[[...]]` outside code. A name with no extension tries `.md`, `.markdown`, `.mdown`, then `.mkd` in the same folder.
- `ApplyEditorFace` sets font family, the selected weight, and size with `TextElement` on the `TextView` and each left-margin control. Those are attached properties. The controls do not have `FontFamily` properties of their own. A pointer click flips a font radio before `Click`. `Font_Click` applies the face from `Tag` and then writes the three `IsChecked` flags.
- A failed tree open reselects the current document, including a file nested under the pinned root. Opening another file does not ask to discard the one on screen.
- Settings are `TextPlus2.toml` beside the program. Save them from the menu handlers after `_optionsReady`, not from `ActualThemeVariantChanged`. Write that file in place.

## Checking the UI

This is a desktop window, not a web app. On Windows, drive it with Windows PowerShell 5.1 (`powershell.exe`), UIAutomation, and user32. Call `SetProcessDpiAwarenessContext(-4)` before reading bounds or capturing. A useful window is about 1000×680, placed near the right edge of the screen.

The tree header and most status text are not exposed. `ZoomCell` has an automation name. Tree rows expose their file name. The Open Folder item's automation name is `Open Folder`, without the ellipsis. A missing name is not a product bug. Confirm behavior: open File, move to Edit, and Undo must be visible without dismissing first. For wrap, a long line is one row with a horizontal scrollbar, then several visual rows on line 1 after Word Wrap. For the tree, open a file under a subfolder and the root folder name must stay put until Follow Open File is checked.
