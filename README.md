# Valerius Mod Stub

A lightweight C# project template for Valheim modding with minimal starter code. Automates the boring parts of mod development, such as building, formatting and preparing files for uploading to Hexium or Thunderstore.

## Features

- **One configuration file:** Set mod details, paths and dependencies in `ModConfig.jsonc`. No need to edit the project file or manually link DLLs.
- **Automated builds:** Validate the setup, format code, clean and compile, then install the mod into a test profile if configured.
- **Automated packaging:** Generate an installable ZIP, including the manifest, and a full-source ZIP ready for sharing.
- **One click testing:** One script handles building, compilation and deployment with custom feedbacl.
- **Build feedback:** Setup errors identify what needs fixing and give examples. Console output stays compact, with a full log available for debugging.

## Contents

- [1. Getting started](#1-getting-started)
  - [1.1 Download the template](#11-download-the-template)
  - [1.2 Install the requirements](#12-install-the-requirements)
  - [1.3 Create your configuration](#13-create-your-configuration)
  - [1.4 Link Valheim and set up testing](#14-link-valheim-and-set-up-testing)
  - [1.5 Build and test the starter mod](#15-build-and-test-the-starter-mod)
- [2. Publishing the mod](#2-publishing-the-mod)
- [3. Developing your mod](#3-developing-your-mod)
  - [3.1 Add your code](#31-add-your-code)
  - [3.2 Add dependencies](#32-add-dependencies)
  - [3.3 Test your changes](#33-test-your-changes)
  - [3.4 Working with a coding assistant](#34-working-with-a-coding-assistant)
- [Useful resources](#useful-resources)
- [Alternative mod templates](#alternative-mod-templates)
- [Source code and issues](#source-code-and-issues)
- [AI declaration](#ai-declaration)

## 1. Getting started

### 1.1 Download the template

On GitHub, select `Code > Download ZIP` and extract the contents into a folder for your mod. Alternatively, clone the repository using Git.

---

### 1.2 Install the requirements

- [Valheim](https://store.steampowered.com/app/892970/Valheim/)
- [.NET SDK 8 or newer](https://dotnet.microsoft.com/download) (the SDK, not the runtime)

  To check if it installed open Command Prompt, type `dotnet --version` and press Enter. If the version is 8 or newer, the SDK is installed.

- [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48)
- [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/)
  Must be installed to the mod profile that is to be used for development.
  If newly installed, start valheim and then close it to update the mod files.  

**Strongly recommended:** [Gale](https://github.com/Kesomannen/gale) for managing dependencies and testing builds. This template will work without Gale, but will not have the same level of features.

[Visual Studio Code](https://code.visualstudio.com/) or another code editor is also recommended.



---

### 1.3 Create your configuration

Open the extracted project folder.

Copy `ModConfig.example.jsonc`, rename the copy to `ModConfig.jsonc` and open it.

> Lines starting with `//` are comments.  
> Keep the GUID and package name consistent after publishing.  
> **Keep `ModConfig.jsonc` private.** It contains local settings and paths. Do not commit, upload or send it to anyone.

Fill in the mod details between the quotation marks.

| Setting | Example | Purpose |
|---|---|---|
| Mod name | `MyMod` | DLL name. Start with a letter and use letters, numbers or underscores. |
| Mod display name | `My First Mod` | Name shown by BepInEx. |
| Mod GUID | `com.yourname.mymod` | Unique identifier for your mod. |
| Mod version | `0.0.1` | Three-part version number. |
| Mod package name | `My_First_Mod` | Thunderstore name. Letters, numbers and underscores only. |
| Mod description | `Adds new building pieces.` | Short description of your mod. |
| Mod website | `https://github.com/YourName/MyMod` | Optional website or repository link. |

---

### 1.4 Link Valheim and set up testing

 Fill in the paths in the bottom half of `ModConfig.jsonc`:

| Setting | Example | Purpose and location |
|---|---|---|
| Valheim Path | `C:/Program Files (x86)/Steam/steamapps/common/Valheim` | Steam: right-click Valheim and select **Manage > Browse local files**. Copy the folder containing Valheim_Data. |
| Mod profile path | `C:/Users/YourName/AppData/Roaming/com.kesomannen.gale/valheim/profiles/MyTestProfile` | In Gale, select **File > Open profile folder**. For manual BepInEx, use the game folder. This is where dependencies are found and test builds are installed. |

Use your own paths with forward slashes (`/`). The build finds the required DLLs and plugins folder automatically. An empty Mod profile path builds without deployment, using BepInEx installed in the game folder.

---

### 1.5 Build and test the starter mod

Save the configuration and double-click `build.cmd`.

**Debug** builds are for testing. **Release** builds are for publishing.

The console stays open after the build. Correct any listed setup errors and run `build.cmd` again. The full output is saved in `.build/Build.log`.

Without automatic deployment, import the installable ZIP from `Releases/` into your mod manager or copy its `plugins/` contents into `BepInEx/plugins/`.

Launch modded Valheim. Open `LogOutput.log` inside your BepInEx folder and search for `DEBUG BUILD` (or your mod display name for a Release build). The starter mod adds no gameplay features.

---

## 2. Publishing the mod

Every normal build creates two ZIPs in `Releases/`:

| File | Purpose |
|---|---|
| `<Mod package name>-<Mod version>.zip` | Installable mod, ready for local import or upload to Thunderstore. |
| `<Mod name>_FullSource.zip` | Editable project for sharing or AI-assisted development. Not an installable mod. |

Before publishing:

1. Replace `icon.png` with a 256 x 256 PNG that's prettier than mine.
2. Replace this README with one describing your mod.
3. Check the version and package details, then run `build.cmd` again.
4. Upload the installable ZIP.

The source ZIP excludes private configuration, DLLs and build output. Check its contents before sharing. Neither ZIP is uploaded automatically. Hexium compatibility has not been verified.

---

## 3. Developing your mod

### 3.1 Add your code


Open `src/Plugin.cs`. 


Try adding `Logger.LogInfo("Hello from my mod!");` inside the `Awake()` method, which runs when BepInEx loads your plugin.

Build again, start the game, and look for the message in `BepInEx/LogOutput.log`.

Add new C# files under `src/` as your mod grows.

For custom icons or asset bundles, create an `assets/` folder. Its contents are copied with your mod.

Renaming the `.csproj` is supported but not necessary.

---

### 3.2 Add dependencies

The following DLLs are found and referenced automatically:

- `assembly_valheim.dll`
- `UnityEngine.dll`
- `UnityEngine.CoreModule.dll`
- `BepInEx.dll`
- `0Harmony.dll`
- `Jotunn.dll` (if installed)

To add a dependency, install the required mod in your testing environment and open `ModConfig.jsonc`. The two lists serve different purposes:

| Setting | Example | Purpose |
|---|---|---|
| Package dependencies | `ValheimModding-Jotunn-2.30.2` | What players need installed. Copy the dependency string from the mod’s Thunderstore page. |
| DLL references | `UnityEngine.UI.dll` | Additional DLLs your C# code needs. Enter the full filename, including `.dll`, in quotes. Separate multiple filenames with commas. |

Only add DLLs your code needs. Game and Unity DLLs do not belong in the package dependencies list.

```jsonc
"Package dependencies": [
  "denikson-BepInExPack_Valheim-5.4.2351",
  "ValheimModding-Jotunn-2.30.2"
],
"DLL references": ["UnityEngine.UI.dll"],
```

This example adds Jötunn as a package dependency and Unity UI as an additional compiler reference. Jötunn is already referenced automatically when installed. Keep the BepInExPack entry, use the installed versions and separate entries with commas.

If your mod needs another plugin to load first, add `[BepInDependency("actual.plugin.guid")]` above the plugin class using its real GUID. The configuration lists do not set loading order.

---

### 3.3 Test your changes

Close Valheim before building, then launch it again to test your changes.

| Action | Result |
|---|---|
| Double-click build.cmd | Build, install for testing if configured, and package. |
| Drag your .csproj onto build.cmd | Debug build for testing only. |
| Drag a source ZIP onto build.cmd | Build the ZIP and update your project automatically if successful. |

Failed builds keep the previous source and test DLL. Successful ZIP builds back up replaced or removed source files in `.build/SourceBackups/`. No manual extraction is needed.

**Manual builds:** Open a terminal in your project folder and run:

```bat
dotnet build -c Debug
dotnet build -c Release
```

Both use the same automation. `dotnet clean -c Debug` removes old Debug output and the deployed generated files if configured.

---

### 3.4 Working with a coding assistant

[`DEVELOPMENT.md`](DEVELOPMENT.md) contains guidelines for AI coding assistants. Add your own project rules as the mod grows.

1. Send the full-source ZIP and ask the assistant to follow `DEVELOPMENT.md`.
2. Describe the change you want and include relevant errors or test results.
3. Save the returned ZIP beside `build.cmd` or in `Releases/` and drag it onto `build.cmd`.
4. Test in-game. A successful build automatically updates your project, keeping `ModConfig.jsonc` unchanged.

Only build trusted ZIPs. Never share private configuration or game DLLs.

---

## Useful resources

- [C# documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [Harmony documentation](https://harmony.pardeike.net/v2/articles/intro.html)
- [Jötunn tutorials](https://valheim-modding.github.io/Jotunn/tutorials/overview.html)
- [Gale FAQ](https://github.com/Kesomannen/gale/wiki/faq)

## Alternative mod templates

My template mostly focuses on build and packaging automation. These independent projects offer different starting points for mod development.

| Template | Development approach |
|---|---|
| [Jötunn Mod Stub](https://github.com/Valheim-Modding/JotunnModStub) | A more comprehensive setup with a Unity project template for custom assets and a publishing script. |
| [Azumatt's templates](https://github.com/AzumattDev/AllManagersModTemplate) | More example and boilerplate code, with specialised templates for [creatures](https://github.com/AzumattDev/CreatureManagerModTemplate), [items](https://github.com/AzumattDev/ItemManagerModTemplate), [skills](https://github.com/AzumattDev/SkillManagerModTemplate) and [pieces](https://github.com/AzumattDev/PieceManagerModTemplate). |
| [Measurity's ModTemplateValheim](https://github.com/Measurity/ModTemplateValheim) | Shared build configuration and automatic references and deployment for multi-mod solutions. |
| [Digitalroot's Mod Repository Template](https://github.com/Digitalroot-Valheim/Digitalroot.Valheim.ModRepoTemplate) | Reusable repository structure for maintaining multiple mods. |

## Source code and issues

[GitHub repository](https://github.com/SevDevonne/valheim-ModStub) · [Report a template issue](https://github.com/SevDevonne/valheim-ModStub/issues)

Submit an issue if there is an issue with the template or there is a feature that you think it needs. I am unable to help with debugging code that is not mine.

Please give as much information as possible and the output from `build.cmd`. Remove private paths and other sensitive information before posting.

## AI declaration

Artificial intelligence was used to assist in developing this mod⸻suggestions and generated code were reviewed and tested by a questionably competent human.
