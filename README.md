# Unofficial Patch for Tales of the Shire

A BepInEx 5 mod that improves *Tales of the Shire*: fixes for the game's own bugs, and a few changes and additions. What it changes, for players: [UnofficialPatch/README.md](UnofficialPatch/README.md) (shipped with the mod); version history: [UnofficialPatch/CHANGELOG.md](UnofficialPatch/CHANGELOG.md).

## Playing it

First install the [BepInEx Pack for Tales of the Shire](https://www.nexusmods.com/talesoftheshirealordoftheringsgame/mods/6) from Nexus Mods: every Tales of the Shire mod needs it to load. Then copy the `UnofficialPatch` folder into the game folder's `BepInEx\plugins\`.

## Building it

The build needs the game installed. Create `Directory.Path.props` in this folder (git-ignored) with the game's path:

```xml
<Project><PropertyGroup><TOTSPath>C:\Program Files (x86)\Steam\steamapps\common\TOTS</TOTSPath></PropertyGroup></Project>
```

```
dotnet build UnofficialPatch\UnofficialPatch.csproj -t:Compile   # compile only
dotnet build UnofficialPatch.sln                                 # build, package and copy into the game's BepInEx\plugins\UnofficialPatch\
```

| Path | What |
|---|---|
| `UnofficialPatch/` | The mod: `Plugin.cs`, one `Patches/<Area>_Patches.cs` per game area, the player README, changelog, `manifest.json` and `icon.png`, the main menu's pictures |
| `BACKLOG.md` | Planned changes, and what is left to decide |
| `Tools/MenuBackgrounds/` | Records the main menu's pictures from the running game |
| `CLAUDE.md` | How the mod is built, tested and documented |

## Licence

The code is under the MIT licence ([LICENSE](LICENSE)). The pictures (`UnofficialPatch/icon.png` and `UnofficialPatch/MenuBackgrounds/`) are screenshots of *Tales of the Shire*, whose look and content belong to its makers.
