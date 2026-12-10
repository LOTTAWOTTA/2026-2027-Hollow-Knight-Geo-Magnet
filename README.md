<img width="3840" height="2160" alt="banner" src="https://github.com/user-attachments/assets/861d6b18-4f2e-4797-935d-eab4780fd3e3" />

 # Hollow Knight Geo Magnet (BepInEx Mod)

A small **Hollow Knight** mod that pulls nearby Geo to the player.

**Author:** LOTTAWOTTA

## What it does

- Pulls nearby Geo toward the Knight automatically.
- Toggle on/off in game with **F6**.
- Shows a small on-screen status when toggled (`Geo Magnet: ON/OFF`).

## Download / file

Ready-to-use mod file:

- `release/GeoMagnet.dll`

You only need this `.dll` file (you do not need to compile anything).

## Requirements

- Hollow Knight (PC version, Steam/GOG)
- Windows
- BepInEx 5 (x64) installed for Hollow Knight

## Installation (step by step)

### 1. Install BepInEx 5 (one time)

1. Download **BepInEx 5 x64** (for Unity Mono games) from the official BepInEx releases:
   - https://github.com/BepInEx/BepInEx/releases
   - Choose a **BepInEx 5** `x64` release (not BepInEx 6).
2. Open your Hollow Knight game folder.
   - Steam: right-click Hollow Knight in Steam -> **Manage** -> **Browse local files**
   - Common path example: `C:\Program Files (x86)\Steam\steamapps\common\Hollow Knight`
3. Extract the BepInEx archive into the Hollow Knight folder.
4. Launch the game once, then close it. This creates BepInEx folders (`plugins`, `config`, etc.).

After this, you should have a folder like:

```text
Hollow Knight\BepInEx\plugins\
```

### 2. Install Geo Magnet

1. Download `release/GeoMagnet.dll` from this repository.
2. Copy `GeoMagnet.dll` into:

```text
Hollow Knight\BepInEx\plugins\
```

You can also place it in a subfolder, for example:

```text
Hollow Knight\BepInEx\plugins\GeoMagnet\GeoMagnet.dll
```

### 3. Run the game

1. Start Hollow Knight.
2. Load your save.
3. Press **F6** to toggle Geo Magnet on/off.

## Controls

- **F6** - toggle Geo Magnet ON/OFF

## If it does not work

### Mod does nothing
- Make sure BepInEx 5 is installed (not BepInEx 6).
- Make sure you downloaded the **x64** version of BepInEx.
- Make sure `GeoMagnet.dll` is inside `Hollow Knight\BepInEx\plugins\`.
- Launch the game once after installing BepInEx, then close and launch again.

### Game crashes or mod does not load
- Check `Hollow Knight\BepInEx\LogOutput.log` for errors.
- Make sure you are using BepInEx 5 (x64).

### I installed it but don't see a message
- The message appears only when you press **F6**.
- The magnet still works when enabled (default is ON).

## Build from source (optional)

You do not need this if you use `release/GeoMagnet.dll`.

- Source: `src/GeoMagnetPlugin.cs`
- Target: .NET Framework-compatible BepInEx 5 plugin (compiled with references from Hollow Knight managed/BepInEx assemblies)

## Files

- `release/GeoMagnet.dll` - ready-to-use mod file
- `src/GeoMagnetPlugin.cs` - source code

## Notes

- This mod only affects local gameplay behavior (Geo pickup pull).
- If you remove the DLL from `BepInEx\plugins`, the mod is fully removed.
