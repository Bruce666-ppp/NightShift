# Development

The v0.2 PowerShell prototype supplied the Win32 binding and dispatch design. Version 0.3 ports it to C# and WPF for a single executable, responsive layout and nonblocking dispatch. The app and Setup use only Windows and .NET Framework libraries.

## Build on Windows

Run from the repository root with Windows PowerShell 5.1 or PowerShell 7 and the system .NET Framework 4.x compiler. No NuGet restore is needed.

```powershell
.\scripts\build.ps1 -Desktop
```

The default build runs engine and packaging checks. Use `-Desktop` on an interactive Windows desktop for WPF checks, or `-Screens` to also refresh the two sample screenshots. Build outputs in `dist` are the two EXEs, portable ZIP and SHA-256 list. Each test run uses an isolated folder under `.build`. PE and ZIP timestamps may differ between builds. The installer embeds that build's exact NightShift.exe.

- `src/Engine.cs` owns task state, local XML persistence and dispatch. A timer advances at most one step per tick. Save Executing before activation. Do not replay input after interruptions.
- `src/Windows.cs` checks the current input desktop, process start time, HWND, thread, title, focus, modifiers and clipboard sequence. The last foreground check and Windows input injection are separate operations. The target must remain stable.
- `src/App.cs` and `Main.xaml` host the bilingual editor and activity views. Only in-memory objects have window bindings.
- `installer/Setup.cs` extracts and verifies the embedded payload for the current user. `src/Shortcut.cs` uses the Windows shell.
- `site/` is a self-contained static site. Open index.html locally. Add `?lang=en` or `?lang=zh` for a specific language.

## Optional tooling

Use Node.js 22+ and Edge. The checked-in brand files and static site require no JavaScript build step.

```powershell
npm install --no-save --no-package-lock sharp@0.35.6 playwright@1.62.1
node scripts/brand.cjs
node tests/site.cjs
```

The brand script regenerates the icon frames and website icons. Rebuild the desktop binaries after changing artwork. The browser test also accepts the published URL as its first argument.

## Release

Review tracked files, keep personal state out of source control and run [acceptance checks](Verification.md). Tag the tested commit, upload the four build outputs to a draft release, compare hashes and publish. Check anonymous downloads before deploying the site. Publish only the `site` tree to the Pages branch `gh-pages`. Verify the live URL, languages and downloads. Update versioned links in the site, tests and READMEs together.
