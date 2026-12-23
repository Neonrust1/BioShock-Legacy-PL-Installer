# BioShock Legacy PL · Windows Installer

**1.0.0-beta** · Windows · C# / .NET Framework · Steam build **27327739**

[English](#english) · [Polski](#polski) · [Nexus Mods review](#nexus-mods-review)

## English

Explore Rapture with Polish menus, dialogue subtitles and all 16 new lore collectibles in Polish. The game keeps its original English voices.

This repository contains the **installer source code**. The translation files and the Windows executable are distributed separately. Building a working installer requires the original translation package embedded in the submitted EXE.

### Using the mod

1. Set the Steam language to **English**. Launch the game once to create your settings, then close it.
2. Extract the mod package and open `BioShock_Legacy_PL.exe`. Check the game folder.
3. Choose whether to enable subtitles and the optional **3440 × 1440** profile. Select **Zainstaluj** to install.
4. To switch back, close the game and select **Przywróć oryginały** in the installer.

The ultrawide profile preserves the UI aspect ratio and sets the field of view to 95°. Some menus and videos retain their 16:9 framing.

## Polski

Wróć do Rapture z polskim interfejsem i napisami dialogowymi. Wśród nowych materiałów znajdziesz **7 dzienników i 9 artykułów prasowych** po polsku. Głosy postaci pozostają angielskie.

Repozytorium zawiera **kod źródłowy instalatora**. Do instalacji spolszczenia potrzebujesz osobnej paczki z plikiem EXE i zasobami tłumaczenia.

### Instalacja i powrót do angielskiej wersji

1. W Steam ustaw język gry na **angielski**. Przy pierwszym uruchomieniu gra utworzy profil ustawień. Zamknij grę przed instalacją.
2. Rozpakuj paczkę moda, otwórz `BioShock_Legacy_PL.exe` i sprawdź folder gry.
3. Wybierz napisy i opcjonalny profil **3440 × 1440** według własnych preferencji. Kliknij **Zainstaluj**.
4. Aby wrócić do angielskiej wersji, zamknij grę i wybierz **Przywróć oryginały** w instalatorze.

Profil ultrawide zachowuje proporcje interfejsu i ustawia pole widzenia na 95°. W części menu i filmów pozostają pasy po bokach.

> **Beta** · Pełna kampania i najnowsze poprawki czcionek wymagają jeszcze sprawdzenia w grze. Jeśli zgłaszasz błąd, dołącz zrzut ekranu, wersję gry i nazwę poziomu.

## Nexus Mods review

| File | What to inspect |
| --- | --- |
| [Installer.cs](Installer.cs) | Build and hash checks, backups, file replacement, optional settings and restoration |
| [Window.cs](Window.cs) | Steam folder detection, Windows Forms interface and command-line entry points |

The installer targets **BioShock Legacy Edition 1.0.29852** on Steam. It checks the game build and file hashes before writing to disk. It does not launch the game or edit save files.

- **Game files** — 25 subtitle files, one localization archive and two font files under `ContentBaked\pc`.
- **Backup** — `Kopia_BioShock_Legacy_PL` in the game directory.
- **Optional settings** — `%APPDATA%\BioshockHD\Bioshock\Bioshock.ini`.
- **Command line** — `/install` or `/restore` followed by the game directory. Command-line installation enables both optional settings.
- **Embedded resource** — a ZIP named `patch` containing the 28 files and the checksum manifest `originals.txt`. No separate installer helper is extracted.

All ten installer checks passed on a test copy. The full campaign and final in-game font rendering still need verification.

<details>
<summary><strong>Rebuild on Windows and verify the submitted resource</strong></summary>

Use PowerShell and the 64-bit .NET Framework 4.x compiler. No external packages are required.

1. Copy `Installer.cs` and `Window.cs` into an empty working directory.
2. Extract `BioShock_Legacy_PL.exe` from the original Nexus Mods submission into the same directory.
3. Run the commands below from that directory. They verify the original file, extract its embedded resource without running the EXE, and compile a separate copy in `rebuild`.

The offsets apply only to the exact SHA-256 verified beta executable. Keep the executable, assets and build output out of source control.


~~~powershell
$ErrorActionPreference = 'Stop'
$file = 'BioShock_Legacy_PL.exe'
if ((Get-FileHash $file).Hash -ne 'F2F198ACF8002E46375534D5CE54BFF494EC6DED6CABBA2AF5784AD0115506C3') { throw 'Unexpected installer' }
$bytes = [IO.File]::ReadAllBytes((Resolve-Path $file).Path)
$size = [BitConverter]::ToInt32($bytes,5920)
if ($size -ne 755258) { throw 'Unexpected resource size' }
New-Item -ItemType Directory -Path rebuild | Out-Null
[IO.File]::WriteAllBytes("$PWD\rebuild\patch.zip",[byte[]]$bytes[5924..(5923+$size)])
if ((Get-FileHash rebuild\patch.zip).Hash -ne 'E53B3CC6F71D5F0E229A26A068BA0B277C80076F13F2F4C9CFF7D9E3C9B81394') { throw 'Resource mismatch' }
Copy-Item Installer.cs,Window.cs -Destination rebuild
Push-Location rebuild
try {
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /r:System.IO.Compression.dll /resource:patch.zip,patch /out:BioShock_Legacy_PL.exe Installer.cs Window.cs
    if ($LASTEXITCODE) { throw 'Build failed' }
} finally { Pop-Location }
~~~

The compiler generates a timestamp and module ID that can differ between builds. Compare the embedded resource and compiled code when reviewing the result.

</details>

## Credits · Podziękowania

- **Cenega** — original Polish localization
- **dzaggiel** — [Polish adaptation for BioShock Remastered](https://steamcommunity.com/sharedfiles/filedetails/?id=1596791825)
- **Majestic and VenomPlay** — Polish subtitles for the director’s commentary
- **weqrt** — original GUI fixes credited in the Remastered package

AI tools assisted with the Legacy adaptation, translation and installer development.
