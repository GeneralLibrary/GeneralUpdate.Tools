# GeneralUpdate.Tools

Cross-platform desktop packaging tool built with **Avalonia 12 + Semi Theme** for the [GeneralUpdate](https://github.com/GeneralLibrary/GeneralUpdate) ecosystem. Generates incremental update patches, extension packages, and OSS configurations.

[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-purple.svg)](https://dotnet.microsoft.com/)
[![Avalonia](https://img.shields.io/badge/Avalonia-12.0-orange.svg)](https://avaloniaui.net/)

## Features

### 📦 Patch Package
Select two directories (old vs new), generate a BSDiff40 differential patch package with one click. Ready for direct consumption by the GeneralUpdate client (v11+).
- **Archive format**: directory-capable GeneralZip formats (zip/7z/tar/tar.gz/tar.bz2/cpio); passwords supported for zip (WinZip AES-256) / 7z. Single-file codecs (gz/bz2/xz/zst/lz4/br) are not offered because a patch is always packaged from a directory.
- **Encrypted packages + auto-upload**: the password is submitted alongside the package in the `Password` form field, over HTTPS only, so the server can hand it to clients.
- 6 manual-input fields, no auto-detection
- Auto-identifies added / modified / deleted files
- Output includes `*.patch` files + `delete_files.json`

### 🧩 Extension Package
Package extension projects as `{Name}_{Version}.zip` with embedded `manifest.json` metadata (name, version, publisher, license, etc.).

### ⚙️ OSS Config
Manage OSS update manifests — compute SHA256 hashes, batch export JSON configurations.
Each record supports the archive `Format` field and an optional `Password` (plain, developer-managed;
zip/7z only), consumed by GeneralUpdate.Core 11+ `OssVersionRecord`.

## i18n & Theme

- **中文 / English** toggle in header
- **Light-only** visual design following the Maxsoleg design system (semantic design tokens, card-based shell, `GuTheme` on top of Semi/Ursa)

## Quick Start

### Prerequisites
- .NET 10.0 SDK
- Windows or Linux

### Run
```bash
cd src
dotnet run
```

### Publish
```bash
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true
dotnet publish -c Release -r linux-x64 -p:PublishSingleFile=true
```

## Project Structure

```
src/
├── GeneralUpdate.Tools.csproj
├── App.axaml                    GuTheme only (light)
├── Themes/                      Design tokens / Semi-Ursa bridges / control themes / styles
├── Models/                      Data models
├── Services/                    Diff / Package / Hash
├── ViewModels/                  MVVM view models
├── Views/                       XAML views (card-based shell)
└── Assets/
```

## Alignment with GeneralUpdate Client

Tools output `.zip` packages are consumed directly by the client Pipeline — no intermediate configuration bridge needed.

## License

Apache 2.0
