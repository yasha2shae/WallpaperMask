WallpaperMask 2.1.1 — source package
Target: Windows 10/11 x64 with .NET Framework 4.x, no network dependencies.
Build: Run Build.ps1 in Windows PowerShell from this folder.
Output: build\WallpaperMask-Setup.exe
Build compiles the app and shared Localization.cs, updates the embedded payload
integrity hashes in a generated installer source, then builds the self-contained installer.

Setup offers 11 languages (English, Russian, German, French, Spanish, Italian,
Polish, Simplified Chinese, Japanese, Hebrew, Arabic). Hebrew and Arabic use
right-to-left layout. On fresh installations the Windows UI language is selected if
supported, otherwise English. Updates default to previous language, startup and
desktop shortcut choices; geometry is retained. Mask enabled state is saved from 2.1.0.
The installer is per-user, does not change Windows system files or wallpaper,
and is not Authenticode-signed.

Optional developer checks (use a writable temporary directory):
  build\WallpaperMask-Setup.exe --self-test "C:\path\to\selftest.txt"
  build\WallpaperMask-Setup.exe --layout-check "C:\path\to\setup-qa"
  build\WallpaperMask.exe --layout-check "C:\path\to\app-qa"
Self-test exercises temporary fresh deployment, upgrade of a different payload,
SHA-256 verification, shortcuts, locale fallback and settings preservation in an
isolated test key. Layout checks render the program's own settings and installer
windows for all 11 locales and test mirrored coordinates and language switching.

  build\WallpaperMask.exe --modal-check "C:\path\to\modal-test.txt"
The modal regression test switches through Hebrew, Arabic, Russian and English, applies and reopens settings using an isolated temporary registry key.