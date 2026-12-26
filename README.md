<div align="center">

# Bulk Crap Uninstaller — Modern Fluent UI

**A modern Windows 11 Fluent Design (WPF) interface built on top of the battle-tested [Bulk Crap Uninstaller](https://github.com/BCUninstaller/Bulk-Crap-Uninstaller) engine.**

Remove large batches of unwanted applications, clean leftover files & registry entries, and manage Windows startup items — now with a fast, clean, Mica-styled Dark & Light UI.

[![Website](https://img.shields.io/badge/Website-Live%20Preview-0E94B8?style=for-the-badge)](https://shambhoo-narwaria.github.io/Uninstaller/)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![WPF Fluent UI](https://img.shields.io/badge/UI-WPF%20%2B%20Fluent%20Design-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/lepoco/wpfui)
[![Platform](https://img.shields.io/badge/OS-Windows%2010%20%2F%2011-0078D6?style=for-the-badge&logo=windows11&logoColor=white)](#system-requirements)
[![License](https://img.shields.io/badge/License-Apache%202.0-10B981?style=for-the-badge)](Licence.txt)

[Website](https://shambhoo-narwaria.github.io/Uninstaller/) • [Download](#download) • [Features](#key-features) • [Modern UI vs Classic](#whats-new-in-the-modern-ui) • [Architecture](#architecture) • [Build & Run](#build--run) • [Credits](#credits--license)

</div>

---

## Key Features

- **Windows 11 Fluent Design** — Native Mica backdrop, rounded corners, clean card-based layout, and instant **Dark / Light Mode** switching.
- **Full Application Discovery** — Detects Desktop apps (MSI, Inno Setup, NSIS, InstallShield), Microsoft Store (UWP/MSIX) apps, Steam games, Oculus, Chocolatey, Scoop, portable apps, Windows Features, and Windows Updates via BCU's `UninstallTools` engine.
- **Smart Search, Filtering, Grouping & Inspector** — Filter by *All*, *Desktop*, *Store*, *Large (>250 MB)*, *Quiet Ready*, or *System*; group by *Publisher*, *Source*, or *Architecture*; sort by *Name*, *Size*, *Install Date*, or *Publisher*; inspect install paths, digital certificates, uninstall commands, and personal notes in a slide-in details panel.
- **Lists & Export** — Import and save `.bcul` uninstall lists, and export visible applications to **JSON**, **XML**, or **CSV**.
- **Bulk, Quiet & Dry-Run Uninstall Queue** — Multi-select apps with a floating action bar showing total space to reclaim, create a Windows System Restore Point automatically, preview changes in **Dry-Run Simulation Mode**, or run standard/silent uninstalls with live progress and abort support.
- **Deep Leftover Cleaner** — Automatically scan for leftover files, folders, and registry keys after uninstalling (or run an on-demand *Program Files* orphan scan), filter by safety confidence (`Very Safe`, `Safe`, `Review`, `Risky`), and optionally back up items before deleting.
- **Startup Manager** — Inspect, search, filter (*All*, *Enabled*, *Disabled*), toggle enable/disable, back up, open locations, or remove Windows startup entries, scheduled tasks, and services.
- **Power Tools Hub** — Uninstall portable/unregistered apps from any folder, create manual System Restore Points, open Windows Features, System Restore Manager, Disk Cleanup, Microsoft Store, Backups, or launch Classic BCUninstaller.
- **Full Classic & CLI Compatibility** — The original WinForms app (`BulkCrapUninstaller`) and CLI (`BCU-console`) remain completely untouched in the solution alongside the new Modern UI (`BulkCrapUninstaller.ModernUI`).

---

## What's New in the Modern UI

| Area | Classic WinForms UI | Modern Fluent UI (`BCUninstaller.Modern`) |
| :--- | :--- | :--- |
| **Framework** | Windows Forms + GDI+ | WPF + [WPF-UI](https://github.com/lepoco/wpfui) (Fluent Design) + MVVM |
| **Appearance** | Legacy Win32 dialogs & custom paint | Native Windows 11 Mica, crisp typography, high-DPI ready |
| **Theme Support** | Partial dark mode overrides | First-class Dark & Light mode with live toggle |
| **Navigation** | Multi-toolbar & nested menus | Clean sidebar workspace (*Apps*, *Leftovers*, *Startup*, *Power Tools*, *Settings*) |
| **Bulk Actions** | Toolbar buttons & wizards | Context-aware floating bottom action bar + live queue modal |
| **Core Engine** | `UninstallTools` | **100% shared `UninstallTools` engine** |

---

## Architecture

The UI redesign keeps BCU's proven detection, uninstallation, and junk-scanning backend completely untouched and decoupled:

```mermaid
flowchart LR
    subgraph Frontends
        M["BulkCrapUninstaller.ModernUI<br/>(WPF + Fluent UI / MVVM)"]
        C["BulkCrapUninstaller<br/>(Classic WinForms)"]
        CLI["BCU-console<br/>(CLI / Automation)"]
    end

    Engine["UninstallTools<br/>(App Discovery, Bulk Uninstall, Junk & Startup)"]

    subgraph Helpers
        H1["StoreAppHelper"]
        H2["SteamHelper"]
        H3["WinUpdateHelper"]
        H4["UninstallerAutomatizer"]
        H5["UniversalUninstaller & Others"]
    end

    M --> Engine
    C --> Engine
    CLI --> Engine
    Engine --> H1
    Engine --> H2
    Engine --> H3
    Engine --> H4
    Engine --> H5
```

### Project Layout

```text
source/
├── BulkCrapUninstaller.ModernUI/   # New WPF + Fluent Design frontend (BCUninstaller.Modern.exe)
│   ├── Views/
│   │   ├── MainWindow.xaml         # FluentWindow shell, Mica backdrop & sidebar navigation
│   │   ├── Pages/                  # AppsPage, LeftoversPage, StartupPage, ToolsPage, SettingsPage
│   │   └── Dialogs/                # UninstallProgressWindow (live bulk queue, Restore Point, Dry-Run)
│   ├── ViewModels/                 # CommunityToolkit.Mvvm view models
│   ├── Models/                     # App, Queue, Leftover & Startup item wrappers
│   ├── Services/                   # IconHelper & JSON AppSettingsService
│   └── Converters/                 # XAML value converters & status/confidence brushes
├── UninstallTools/                 # Core BCU detection, uninstall & leftover engine (untouched)
├── BulkCrapUninstaller/            # Original WinForms UI (untouched)
├── BCU-console/                    # Command-line interface (untouched)
└── *Helper/                        # Store, Steam, Windows Update, Oculus & Automatizer helpers
```

---

## System Requirements

- **OS:** Windows 10 (1809+) or Windows 11 *(Windows 11 recommended for native Mica backdrop)*
- **Runtime:** [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) (not required for self-contained builds)
- **Permissions:** Administrator privileges recommended for full system-wide uninstallation and leftover cleanup

---

## Download

Download the latest release directly from the **[Releases page](https://github.com/shambhoo-narwaria/Uninstaller/releases/latest)**:

- **Single-File Installer (Recommended):** Download **`uninstaller.exe`** and run it to install Bulk Crap Uninstaller Modern UI + all helper tools + Start Menu shortcut automatically.
- **Portable Archive:** Download `BCUninstaller-Modern-vX.Y.Z-win-x64.zip`, extract it anywhere, and run `BCUninstaller.Modern.exe`.

*(Requires [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0).)*

---

## Build & Run

### Prerequisites
- **Visual Studio 2022** with the **.NET desktop development** workload *(required because `UninstallTools` uses a Windows `Scripting` COM reference built via full MSBuild)*
- **.NET 8.0 SDK**

### 1. Clone the Repository
```powershell
git clone https://github.com/shambhoo-narwaria/Uninstaller.git
cd Uninstaller
```

### 2. Build
**Option A — Visual Studio 2022 (Recommended):**
1. Open `source/BulkCrapUninstaller.sln`.
2. Right-click **`BulkCrapUninstaller.ModernUI`** -> **Set as Startup Project**.
3. Press **F5** (or build the whole solution so all helper executables are placed in `bin/Debug/`).

**Option B — Command Line (MSBuild):**
```powershell
# Restore NuGet packages
dotnet restore source\BulkCrapUninstaller.ModernUI\BulkCrapUninstaller.ModernUI.csproj

# Build using Visual Studio 2022 MSBuild
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" `
    source\BulkCrapUninstaller.ModernUI\BulkCrapUninstaller.ModernUI.csproj `
    /p:Configuration=Release /m:1 /nr:false /v:minimal
```

### 3. Run
Launch the compiled binary from:
```text
bin\Debug\BCUninstaller.Modern.exe      (or bin\Release\BCUninstaller.Modern.exe)
```

> [!TIP]
> **Testing Safely:** Always test bulk uninstallation and leftover deletion inside **Windows Sandbox** or a dedicated VM rather than on your primary machine.

---

## Contributing

Contributions, UI polish, bug reports, and feature ideas are welcome!
1. Fork the repository and create a feature branch (`git checkout -b feature/my-improvement`).
2. Follow the guidelines in [CONTRIBUTING.md](CONTRIBUTING.md).
3. Open a Pull Request describing your changes (include screenshots for UI updates).

---

## Credits & License

- **Upstream Project:** Forked from [BCUninstaller/Bulk-Crap-Uninstaller](https://github.com/BCUninstaller/Bulk-Crap-Uninstaller) — originally created by **Marcin Szeniak ([Klocman](https://github.com/Klocman))**.
- **UI Framework:** Powered by [WPF-UI](https://github.com/lepoco/wpfui) and [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet).
- **License:** Licensed under the **Apache License 2.0** — free for personal and commercial use. See [Licence.txt](Licence.txt) and [NOTICE](NOTICE) for full details.
