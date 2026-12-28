# WallpaperMask

A lightweight Windows utility that visually hides unwanted desktop watermarks, text, and other overlays by drawing a matching section of your wallpaper over a customizable area. It works independently of the watermark's origin and does not modify Windows system settings or files.

## Download

Version **2.0.0**, Windows 10/11 x64. [Download WallpaperMask-Setup.exe](downloads/v2.0.0/WallpaperMask-Setup.exe?raw=true) or view the [download folder](downloads/v2.0.0/).

The installer is not Authenticode-signed; Windows may display an unknown-publisher warning. Verify the release SHA-256 before running it.

SHA-256 (original 2.0.0 installer, also in [SHA256SUMS.txt](downloads/v2.0.0/SHA256SUMS.txt)):
```
9f6a867fbe68ae9b1ced97fed7d088914a2e953a0d469840eed30821533b2e20
```

## Features

- Desktop-only, click-through wallpaper overlay on the primary display.
- Adjustable width, height, and right/bottom offsets at different display scales.
- English and Russian interface, tray controls, and optional startup with Windows.
- Refreshes when the wallpaper changes; supports common wallpaper placement modes.
- Per-user installation, optional desktop shortcut, and standard uninstall entry.
- No network service or telemetry implemented in the source.

## Usage

1. Run the setup and select a language.
2. Choose whether to create a desktop shortcut and start with Windows.
3. Double-click the tray icon to adjust the mask rectangle.
4. Toggle or exit from the tray to reveal the original watermark again.

The overlay is cosmetic only: it covers the selected desktop area without removing the underlying content or altering Windows configuration. It is intended for the primary monitor; verify the layout on your own display.

## Build from source

On Windows 10/11 x64 with .NET Framework 4.x and Windows PowerShell, run from the source folder:

```powershell
.\Build.ps1
```

The script compiles the application and the self-contained installer into `build\`, embedding the icon and application with SHA-256 integrity checks. See [README.txt](README.txt) for the built-in installer self-test and layout check options.

## Русский

WallpaperMask визуально скрывает водяные знаки, надписи и другие нежелательные элементы на рабочем столе Windows, накладывая совпадающий фрагмент обоев на выбранную область. Программа не изменяет настройки или системные файлы Windows.

Поддерживаются Windows 10/11 x64, выбор русского или английского языка, настройка размеров и положения маски, значок в трее и опциональный автозапуск. Установщик не подписан цифровой подписью.

## Credits

Project by 2shae.
