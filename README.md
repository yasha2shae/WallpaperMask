# WallpaperMask

A lightweight Windows utility that visually hides unwanted desktop watermarks, text, and other overlays by drawing a matching section of your wallpaper over a customizable area. It works independently of the watermark's origin and does not modify Windows system settings or files.

## Download

Version **2.1.1**, Windows 10/11 x64. [Download WallpaperMask-Setup.exe](downloads/v2.1.1/WallpaperMask-Setup.exe?raw=true) or view the [download folder](downloads/v2.1.1/).

The installer is not Authenticode-signed; Windows may display an unknown-publisher warning. Verify the release SHA-256 before running it.

SHA-256 (2.1.1 installer, also in [SHA256SUMS.txt](downloads/v2.1.1/SHA256SUMS.txt)):
```
09d2e2fcc176c2db542bf8039850725f8db166604cfb68dee1b4d8a30dee737c
```

## Version 2.1.1

Fixed the settings dialog closing unexpectedly when switching to Hebrew or Arabic. The selected RTL language now remains active after Apply and reopening settings.

## Features

- Desktop-only, click-through wallpaper overlay on the primary display.
- Adjustable width, height, and right/bottom offsets at different display scales.
- Windows 11-inspired settings and setup, with 11 languages: English, Russian, German, French, Spanish, Italian, Polish, Simplified Chinese, Japanese, Hebrew, and Arabic.
- Mirrored right-to-left settings and setup for Hebrew and Arabic, and RTL tray menus.
- Fresh installations select the Windows display language when supported, falling back to English. Updates retain the existing language unless you select another.
- Existing mask size, position, enabled state (saved from 2.1.0 onward), startup and desktop shortcut preferences are retained by default during updates.
- Refreshes when the wallpaper changes; supports common wallpaper placement modes.
- Per-user installation, optional desktop shortcut, and standard uninstall entry.
- No network service or telemetry implemented in the source.

## Usage

1. Run the setup and select a language if desired (Windows display language by default on fresh installations). To update, run the new installer over the existing version.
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

Поддерживаются Windows 10/11 x64 и 11 языков: английский, русский, немецкий, французский, испанский, итальянский, польский, упрощённый китайский, японский, иврит и арабский. Для иврита и арабского интерфейс зеркальный. При первой установке выбирается язык Windows (если он не поддерживается — английский), при обновлении сохраняются язык, размеры и положение маски, автозапуск и ярлык, если пользователь не меняет соответствующие параметры. Начиная с 2.1.0 сохраняется также состояние маски. Интерфейс оформлен в стиле Windows 11. Установщик не подписан цифровой подписью.

## Credits

Project by 2shae.
