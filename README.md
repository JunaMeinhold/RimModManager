# RimModManager

<div align="center">

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-14.0-239120?style=for-the-badge&logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)
![ImGui](https://img.shields.io/badge/ImGui-UI-orange?style=for-the-badge)

</div>

A modern, high-performance mod manager for RimWorld built with .NET 10 and ImGui, offering superior speed and efficiency over RimSort and RimPy through native AOT compilation and GPU acceleration.

---

## :sparkles: Features

### :dart: Core Functionality
- **Automatic Mod Sorting** - Topological sorting based on mod metadata, community rules and your own rules
- **Load Order Editing** - Drag and drop to reorder, then save to `ModsConfig.xml` and launch the game
- **Profile Management** - Create, apply, rename and delete mod configurations
- **Problem Detection** - Flags missing dependencies, incompatible mods, wrong load order and unsupported game versions
- **Missing Dependency Prompt** - Offers to activate missing dependencies before sorting
- **Rules Databases** - Downloads community and Steam rules from [RMM.Database](https://github.com/JunaMeinhold/RMM.Database)
- **No Version Warning** - Hides game version warnings for mods listed by [No Version Warning](https://github.com/emipa606/NoVersionWarning)
- **Git Mod Updates** - Checks and updates local mods that are git repositories

### :rocket: Advanced Features
- **Texture Optimization** - Converts PNG and JPG textures to DDS (BC7/BC1) on the GPU using separate worker processes
- **Search and Filtering** - Filter mods by name, author, path, package ID, or messages
- **Mod Categorization** - Filter by mod type (Base, DLC, Local, Steam Workshop)
- **Visual Feedback** - Icons, colors, and preview images for better mod identification
- **Rule Editor** - Edit the rules of a single mod from its context menu
- **Multi-Language Text** - Displays CJK (Chinese, Japanese, Korean), Cyrillic, and Thai characters

## :building_construction: Architecture

| Project | Purpose |
| --- | --- |
| `RimModManager` | The application: UI (Hexa.NET.KittyUI), mod loading, sorting, profiles and problem checks |
| `GPUWorker` | Worker process for texture conversion (Direct3D 11) |
| `WorkerShared` | IPC messages, server and client shared by both |

The application starts eight `GPUWorker` processes and talks to them over TCP on port 22984, using a binary message protocol. Outgoing messages go through a send queue, so each connection has a single writer.

## :clipboard: Requirements

- **OS**: Windows
- **RimWorld**: Installation paths are detected from the game's log, or can be set manually
- **GPU**: Direct3D 11 (texture optimization)

To build from source:

- .NET 10 SDK
- Visual Studio C++ build tools (only for Native AOT publishing)

## :hammer: Building

```powershell
git clone https://github.com/JunaMeinhold/RimModManager.git
cd RimModManager
dotnet build
```

To publish with Native AOT, run both commands from a Developer PowerShell for Visual Studio. They write to the same folder because the application expects `GPUWorker.exe` next to it:

```powershell
dotnet publish RimModManager/RimModManager.csproj -c Release -r win-x64 -o publish
dotnet publish GPUWorker/GPUWorker.csproj -c Release -r win-x64 -o publish
```

If publishing fails with `'vswhere.exe' is not recognized`, add `C:\Program Files (x86)\Microsoft Visual Studio\Installer` to your `PATH`.

A plain `dotnet build` puts the two programs in separate folders, so copy the `GPUWorker` output next to `RimModManager` before using texture optimization.

### Build Options

The Steam Workshop browser is disabled by default. To enable it, define `BUILD_STEAM_BROWSER` and uncomment the matching package references in `RimModManager.csproj`.

## :book: Usage

1. **First Launch**: The application tries to detect your RimWorld paths. If that fails, you are asked to select them. They can be changed later under *File > Settings*.

2. **Managing Mods**:
   - Inactive mods are on the left, active mods in load order in the middle, and details of the selected mod on the right
   - Double-click or press Enter to activate or deactivate a mod
   - Drag and drop to reorder
   - Right-click a mod to open its folder or web page, or to edit its rules

3. **Buttons**:
   - *Refresh* rescans the mod folders
   - *Clear* clears the active list
   - *Restore* reloads the saved load order
   - *Sort* orders the active mods
   - *Save* writes the load order to the game's configuration
   - *Run* starts RimWorld

4. **Profiles**: Create, manage and apply them from the *Profiles* menu.

5. **Updates**: The *Updates* menu applies to local git mods. Steam Workshop mods are updated by Steam. Updating resets the mod to the remote default branch, so local commits are discarded.

6. **Texture Optimization**: Open *Textures*, choose the options and press *Convert*. This processes local and Workshop mods. Use *Dry Run* to try it without writing files.

## :gear: Configuration

Everything is stored in `%AppData%\RimModManager`:

- `config.json` - Game, config and Workshop paths
- `profiles/` - Saved mod profiles
- `database/` - Rules databases, including your `customRules.json`
- `logs/` - Log files
- `imgui.ini` - Window layout

## :wrench: Key Technologies

- **UI**: Hexa.NET.KittyUI (ImGui)
- **Serialization**: System.Text.Json
- **Git**: LibGit2Sharp
- **Graphics**: Direct3D 11 and DirectXTex for texture conversion

## :handshake: Contributing

Contributions are welcome! If you have ideas for improvements or new features, feel free to:
- Submit a pull request
- Open an issue for bug reports or feature requests
- Improve documentation

## :page_facing_up: License

This project is licensed under the MIT License. See the [LICENSE.txt](LICENSE.txt) file for details.

## :pray: Acknowledgments

- RimWorld by Ludeon Studios
- ImGui by Omar Cornut
