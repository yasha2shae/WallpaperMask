WallpaperMask 2.0.0 — source package
Target: Windows 10/11 x64 with .NET Framework 4.x, no network dependencies.
Build: Run Build.ps1 in Windows PowerShell from this folder.
Output: build\WallpaperMask-Setup.exe
The build script compiles the app, updates the two embedded payload integrity hashes
in a generated installer source copy, then compiles the self-contained installer.

Setup installs only for the current user, offers English/Russian, optional desktop shortcut,
autostart and launching after setup. It writes the app language and retains saved mask geometry.
It does not change boot options, drivers, Windows files or wallpaper settings.
The executable is not Authenticode-signed. Windows may display a publisher warning.

Optional developer checks:
  build\WallpaperMask-Setup.exe --self-test "C:\path\to\selftest.txt"
  build\WallpaperMask-Setup.exe --layout-check "C:\path\to\qa"
The self-test uses an isolated temporary directory; the layout check renders only the installer.
