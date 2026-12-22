<p align="center">
  <img src="PCLX.Interface/Images/icon.png" width="128" height="128" alt="Plain Craft Launchx icon">
</p>

<h1 align="center">Plain Craft Launchx</h1>

<p align="center">
  <b>A custom Windows launcher for Minecraft: Java Edition, derived from Plain Craft Launcher Community Edition (PCLCE).</b><br>
  Install game versions and mod loaders, discover community content, and manage your Minecraft instances in one place.<br>
  Built with C#, .NET and WPF, with a shared launcher core and a customizable desktop interface.
</p>

<p align="center">
  <img alt="C# 14" src="https://img.shields.io/badge/C%23-14-239120?style=flat-square">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512bd4?style=flat-square&logo=dotnet&logoColor=white">
  <img alt="UI framework" src="https://img.shields.io/badge/UI-WPF-0078d0?style=flat-square">
  <img alt="Platform" src="https://img.shields.io/badge/Platform-Windows-0078d0?style=flat-square&logo=windows11&logoColor=white"><br>
  <img alt="Architecture" src="https://img.shields.io/badge/Architecture-x64%20%7C%20ARM64-2ea44f?style=flat-square">
  <img alt="License" src="https://img.shields.io/badge/License-See%20notices-8a8a8a?style=flat-square">
  <img alt="Version 2.15.1" src="https://img.shields.io/badge/Version-2.15.1-6366f1?style=flat-square">
</p>

## Features

- **Game installation:** download Minecraft versions and install Forge, NeoForge, Fabric, Quilt and OptiFine, with compatibility checks in the installation interface.
- **Community content:** browse CurseForge and Modrinth resources, download mods and modpacks, and import existing modpacks.
- **Account management:** manage Microsoft, offline and external authentication profiles, including player skins.
- **Launch configuration:** manage game instances, Java installations and launch settings, with logs for troubleshooting.
- **Desktop customization:** configure the launcher appearance and homepage through the WPF interface.

## Documentation

| Resource | Description |
| --- | --- |
| [PCLX.Core overview](PCLX.Core/README.md) | Introduction to the community-maintained launcher core |
| [Database notes](PCLX.Core/App/Database/README.md) | Database implementation documentation |
| [Build workflow](.github/workflows/reusable-build.yml) | CI build configuration and environment variables |
| [Third-party notices](PCLX.Interface/Resources/Notices/SourceNotices.txt) | Attribution and license notices for adapted source files |

## Project Structure

| Path | Function |
| --- | --- |
| `PCLX.App/` | Executable entry point, host lifecycle services, service composition and application resource loading |
| `PCLX.Interface/` | WPF pages, controls, animation, themes, progress presentation and presentation adapters |
| `PCLX.Minecraft/` | Game versions, installation tasks, launch sessions, authentication, Java and instance management |
| `PCLX.Core/` | Configuration, lifecycle contracts, logging, storage, networking, task processing and shared utilities |
| `PCLX.Core.Test/` | MSTest tests for core services, Minecraft utilities, storage, networking and UI components |
| `.github/workflows/` | Build, test and release automation |
| `scripts/build-release.ps1` | Local single-file release publishing and executable replacement script |
| `build.cmd` | Windows entry point for the local release script |
| `global.json` | .NET SDK selection and roll-forward policy |
| `PCLX.slnx` | Solution containing the application, core and tests |

The dependency direction is `App ? Interface + Minecraft + Core`, `Interface ? Minecraft + Core`, and `Minecraft ? Core`. There are no reverse project references. See [ARCHITECTURE.md](ARCHITECTURE.md) for ownership, host-provided resources and the remaining compatibility adapters.

Configuration keys, defaults and storage sources are registered in `PCLX.Core/App/Configuration/ConfigService.Registration.cs`; keep these entries in sync with accessors and group scopes in `Config.cs` and `States.cs`. Register configuration observers in `_InitializeObservers`. Lifecycle services implement `ILifecycleService` explicitly. Core services are listed in `PCLX.Core/App/IoC/LifecycleServiceTypes.cs`; application, game and interface services are composed in `PCLX.App/ServiceComposition.cs`, then ordered by lifecycle state and descending priority. Register RPC functions with `RpcService.AddFunction` and elevated operations with `PromoteService.AddOperationFunction`.

`PCLX.Core/Build/BuildSecrets.targets` embeds build-time `PCL_*` environment variables as a binary resource when `PCL_WRITE_SECRET` exists. The resource is refreshed when those variables change; it contains no values when the flag is absent. Existing release scripts and CI environment variables continue to work.

## Getting Started

#### Requirements

- Windows for running the WPF application and its tests.
- .NET 10 SDK. [global.json](global.json) requests `10.0.100` and allows roll-forward to later stable .NET 10 feature bands.
- Network access to restore NuGet dependencies and use online launcher services.
- A Java runtime compatible with the Minecraft version you want to launch; Java settings are managed separately from the launcher's .NET runtime.

Run the following commands from the repository root in PowerShell.

#### Build and Run

```powershell
dotnet restore "PCLX.slnx"
dotnet build "PCLX.slnx" -c Debug -p:Platform=x64
dotnet run --project "PCLX.App/PCLX.App.csproj" -c Debug -p:Platform=x64
```

The application and core target `net10.0-windows` with C# 14. The solution defines `Debug`, `CI`, `Release` and `Beta` configurations, with `AnyCPU`, `x64` and `ARM64` platforms.

Build outputs are centralized by `Directory.Build.props` under the ignored `artifacts/` directory. Binaries use `artifacts/bin/<project>/<platform>/<configuration[_runtime]>/`, and intermediate files and NuGet restore data use `artifacts/obj/<project>/<platform>/`. Default publish output uses `artifacts/publish/<project>/<configuration[_runtime]>/`; an explicit `-o` still overrides it. Old module-local `bin/` and `obj/` folders can be deleted after closing the IDE and stopping builds.

#### Publish

To create a self-contained x64 release in `artifacts/publish/PCLX.App/release_win-x64/`:

```powershell
dotnet publish "PCLX.App/PCLX.App.csproj" -c Release -p:Platform=x64 -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The executable is named `PCLX.App.exe`. For an ARM64 build, use `-p:Platform=ARM64 -r win-arm64` and a separate output directory. Self-contained publishing includes the .NET runtime; it does not include the Java runtime required by Minecraft.

For the repository's one-click x64 release build:

```powershell
.\build.cmd --no-pause
```

This wrapper invokes `scripts/build-release.ps1`, keeps the published files and build log under `artifacts/publish/PCLX.App/one-click/<build-id>/`, isolates each build's binaries and intermediate files under `artifacts/one-click/<build-id>/`, and copies the resulting executable to the repository root. If a root executable already exists, the script backs it up under `%USERPROFILE%/.Config/.backup/` before replacing it. Close the running launcher before rebuilding this way.

#### Online Service Configuration

The build target supports build-time service settings through environment variables. Set these in the same shell before building or publishing when the corresponding integration is needed:

| Variable | Purpose |
| --- | --- |
| `PCL_WRITE_SECRET` | Set to `1` to embed service settings during compilation |
| `PCL_MS_CLIENT_ID` | Microsoft OAuth application client ID |
| `PCL_CURSEFORGE_API_KEY` | CurseForge API access |
| `PCL_SENTRY_DSN` | Sentry diagnostics integration |
| `PCL_GITHUB_SHA` | Build revision metadata |

The CI workflow supplies these values through its environment. The local `build.cmd` wrapper supplies a Microsoft client ID and enables embedding; configure other integrations as needed for your own build.

#### Checks

```powershell
dotnet build "PCLX.slnx" -c Release -p:Platform=x64
dotnet test "PCLX.Core.Test/PCLX.Core.Test.csproj" -c Debug -p:Platform=x64
```

The test project is excluded from the solution's default build, so run it explicitly. Tests include configuration validation, cache and storage behavior, hashing, encryption, Minecraft saves, Java discovery, networking and WPF components. Some tests depend on local resources, network access or a Windows desktop environment.

## Credits and License

Plain Craft Launchx is an independent third-party customization based on PCLCE. Credit goes to 龙腾猫跃 for the original Plain Craft Launcher and to PCL Community and its contributors for the community edition and launcher core.

The repository includes [Apache License 2.0](LICENSE), and [PCLX.Core](PCLX.Core/README.md) identifies Apache 2.0 as its license. It also retains the upstream [PCL distribution license and repository usage guide](PCLX.App/LICENCE), plus [source attribution notices](PCLX.Interface/Resources/Notices/SourceNotices.txt) and [component license metadata](PCLX.App/metadata.json). Refer to those files for the terms and notices associated with the corresponding code and resources.
