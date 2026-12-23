# BioShock Legacy PL 1.0.0 beta - Windows installer source

For Nexus Mods manual review. Installer.cs and Window.cs are the complete C# sources for the installer. No external packages are required. The installer uses a local ZIP embedded as the .NET resource named patch. This repository excludes the game and translation assets. Reviewers with the original submission can extract the exact resource without executing the installer.

## Rebuild on Windows

Use PowerShell and the 64-bit .NET Framework 4.x compiler. In a separate directory, extract BioShock_Legacy_PL.exe from the original Nexus submission. Copy only that EXE to the directory containing the two .cs files. Do not commit the EXE, extracted assets or build output. Run the following in that directory. The offsets apply exclusively to the SHA-256 verified file.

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

The compiler can produce different timestamps and module identifiers. Compare the embedded resource and compiled code rather than relying solely on the rebuilt EXE hash.

## Scope

The installer reads Steam library paths and checks the game build and file hashes. It backs up and replaces localization, subtitle and font files under ContentBaked/pc. Optional profile settings affect Bioshock.ini in the current user's roaming profile. It supports restoration and the command-line switches /install and /restore with the game directory as argument. It does not launch the game. The embedded ZIP contains 28 game files and originals.txt, a checksum manifest. No compiled install helper is extracted.
