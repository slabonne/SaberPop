# SaberPop

**Draw and holster your sabers in the middle of a song, lightsaber style.**

A [BSIPA](https://github.com/nike4613/BeatSaber-IPA-Reloaded) mod for **Beat Saber 1.40.8 (PC)**.
Your sabers start the song holstered; press a button on your controller and the blade extends
with a sound and a short vibration. Press it again to put it away.

![SaberPop demo: the sabers are drawn mid-song](docs/demo.gif)

## Features

- **Y** (left controller) draws or holsters the left saber, **B** (right controller) the right one.
- A holstered saber is invisible and **cuts nothing**.
- During a map, Y and B no longer pause the game. The menu button still does.
- Animated blade: choose the speed curve and the duration, and whether the hilt stays visible.
- **18 built-in sound styles** in 5 categories: 8 lightsabers and 10 swords
  (rapier, dagger, katana, claymore…). All sounds were generated for this mod: no movie clips.
- Controller vibration on draw and holster.
- **Auto draw**: each saber draws itself just before the first block of its color.
- Works with the base sabers and with custom sabers (CustomSabersLite).

## Requirements

| | Version |
|---|---|
| Beat Saber (PC, Steam or Oculus) | **1.40.8** |
| BSIPA | 4.3.0 or later |
| SiraUtil | 3.2.0 or later |
| BeatSaberMarkupLanguage (BSML) | 1.12.0 or later |

The easiest way to get the dependencies is [BSManager](https://github.com/Zagrios/bs-manager):
open your 1.40.8 instance, go to **Mods**, and install **SiraUtil** and **BeatSaberMarkupLanguage**
(BSIPA comes with them).

Tested with Meta Quest controllers (Y/B are the "secondary" buttons). Other controllers that
expose a secondary button through OpenXR should work too.

## Installation

1. Install the dependencies above.
2. Download `SaberPop.dll` from the [Releases](../../releases) page.
3. Copy it into the `Plugins` folder of your game.
   With BSManager: right-click your instance > **Open folder**, then `Plugins`.
4. Start the game. The **SaberPop** button appears in the **Mods** column of the main menu.

## How to use

| Button | Action |
|---|---|
| **Y** (left controller) | Draw / holster the left saber |
| **B** (right controller) | Draw / holster the right saber |
| Menu button | Pause, as usual |

## Settings

In game: **SaberPop** button in the Mods column of the main menu,
or, when choosing a map, **Mods** tab > **SaberPop** in the left panel.

| Setting | What it does | Default |
|---|---|---|
| Enabled | Turns the mod on or off (next map). When off, the other settings are greyed out. | On |
| Sabers at song start | **Hidden**: sabers start holstered. **Drawn**: sabers start out. | Hidden |
| Always show hilt | Only the blade extends and retracts; the hilt stays visible. | Off |
| Blade speed | Fast then slow, Linear, or Slow then fast. | Fast then slow |
| Animation duration | Time for the blade to extend or retract (0.1 to 1.5 s). | 0.5 s |
| Sound category | Lightsaber, Light Blade, Saber, Sword or Heavy Sword. | Lightsaber |
| Sound style | Draw and holster sounds, among the styles of the chosen category. Plays a preview on change. | Classic Jedi |
| Saber volume | Volume of the draw and holster sounds (0 = mute). | 70 % |
| Vibration | Controller vibration when a saber is drawn or holstered. | On |
| Auto draw | Each saber draws itself just before the first block of its color (red left, blue right). Not available when sabers start Drawn. | Off |
| Auto draw timing | How many seconds before the first block the blade is fully out (0 to 2 s). | 0.3 s |

Settings are saved in `UserData\SaberPop.json` in the game folder.

### Sound styles

| Category | Styles |
|---|---|
| Lightsaber | Classic Jedi, Red Sith, Deep Master, Swift Padawan, Unstable Blade, Double Blade, Steady Hum, Explosive Ignition |
| Light Blade | Rapier, Light Sword, Dagger |
| Saber | Cavalry Saber, Katana |
| Sword | Sword, Bastard Sword |
| Heavy Sword | Heavy Sword, Two-Handed Sword, Claymore |

## Building from source

You need:

- Windows, with **Visual Studio 2022 (17.13 or later)** or **Visual Studio 2026**, or the .NET SDK
  (the project targets .NET Framework 4.7.2; the reference assemblies come from NuGet).
- A Beat Saber 1.40.8 install with SiraUtil and BSML, launched at least once.
  The project references the game's DLLs directly, nothing is bundled in this repository.

### Point the project to your game folder

The game folder is read from the `BeatSaberDir` property. Pick one of these:

- **Recommended:** create a `SaberPop.csproj.user` file next to `SaberPop.csproj`
  (it is ignored by git):

  ```xml
  <Project>
    <PropertyGroup>
      <BeatSaberDir>C:\Path\To\BSManager\BSInstances\1.40.8</BeatSaberDir>
    </PropertyGroup>
  </Project>
  ```

- Or pass it on the command line:

  ```
  dotnet build -c Release /p:BeatSaberDir="C:\Path\To\BSManager\BSInstances\1.40.8"
  ```

### Build

Open `SaberPop.slnx`, pick **Release**, then **Build**, or run `dotnet build -c Release`.
The DLL is written to `bin\Release\net472\SaberPop.dll` and copied automatically into the
game's `Plugins` folder.

### Check it loaded

Start the game, then look for `SaberPop loaded` in `Logs\_latest.log`.

## Project layout

| Folder | Content |
|---|---|
| `Configuration/` | Saved settings (`PluginConfig`) |
| `Gameplay/` | Draw / holster logic, blade animation, sounds, cut and pause blocking |
| `Installers/` | Zenject installers (menu and game) |
| `UI/` | Settings screens (BSML) and menu button |
| `Sounds/` | Draw (`open_*`) and holster (`close_*`) sounds, embedded in the DLL |

## License

[MIT](LICENSE). The sounds in `Sounds/` were made for this mod and are covered by the same license.

Beat Saber is a trademark of Beat Games. This mod is not affiliated with or endorsed by Beat Games.
