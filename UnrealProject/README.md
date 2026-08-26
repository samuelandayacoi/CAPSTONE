# CAPSTONE Unreal - IT Working Student Simulator (Photoreal - Not Roblox/Minecraft)

Unreal 5.5+ First-Person, **Lumen + Nanite + Megascans** - reality graphics.

## Why Unreal for Reality?
- **Lumen Global Illumination + Reflections**: Hardware ray-traced, infinite bounce - vs Unity URP flat `m.color` cubes. Out-of-box photoreal.
- **Nanite Virtualized Geometry**: Street meshes (asphalt, buildings) high-poly without draw calls.
- **Megascans Bridge**: Quixel PBR 2K-8K `Albedo/Normal/Metal/Rough/AO` free with Unreal - `Asphalt, Concrete, Wood, Plaster, Metal, RoofTiles` CC0.
- **Niagara VFX**: Rain 2000 heavy / 900 light `Box 60x60 speed 12 lifetime 1.2` + Flood water ripple shader vs Unity ParticleSystem flat color.

## Structure (Port of Unity C# managers at `../UnityProject/Assets/_Project/Scripts/Managers/`)

- `Source/CAPSTONE/CAPSTONE.Build.cs` - Module with `EnhancedInput, UMG, Niagara`
- `Source/CAPSTONE/CAPSTONETimeManager.h/.cpp` - 10min day `600s 06:00-22:00 1.6x 96x`, `On6AMCheck` for Weather
- `Source/CAPSTONE/CAPSTONEWeatherManager.h/.cpp` - `Heavy 0.3 Light 0.3 60% independent cancel School/Work`, `Flood Lv2`, `Niagara Heavy/Light + FloodWaterPlane y -60->20`
- `Source/CAPSTONE/CAPSTONEPCSystem.h/.cpp` - `Potato 0.7x -> Dream 2.0x` `300/1500/3500/6000 PHP`, `durability 100 break 0.1`
- `Content/CAPSTONE/Maps/Main.umap` (create in Editor: `File -> New Level -> Open World`) - Place `HOME -2000,0,800`, `SCHOOL -800,0,2200`, `7-11 1400,0,2000`, `PC Shop 2200,0,1000`, `BusStop 500,0,500`, `Flood Plane`, `DirectionalLight 50,-30 Lumen`, `SkyAtmosphere + VolumetricCloud + ExponentialHeightFog`
- `Config/DefaultEngine.ini` - `r.Lumen.HardwareRayTracing=1, r.Shadow.Virtual.Enable=1, r.GenerateMeshDistanceFields=1`, `EditorStartupMap/Main = /Game/CAPSTONE/Maps/Main`

## Install & Open (Unreal not yet installed on this Mac - no Epic)
1. Install **Epic Games Launcher** from `epicgames.com` -> Install **Unreal Engine 5.5** (60GB)
2. Epic -> Library -> Launch 5.5 -> Browse -> Select `UnrealProject/CAPSTONE.uproject` -> Open
3. First open: `Tools -> Enable Plugin MegascansPlugin` (Quixel Bridge) -> Restart
4. Create Level: `File -> New Level -> Open World` -> Save as `Content/CAPSTONE/Maps/Main`
5. Enable in `Project Settings -> Rendering`: `Lumen Global Illumination = Surface Cache + Hardware RayTracing`, `Nanite = On`, `Virtual Shadow Maps = On`
6. Import Megascans: Bridge -> `Asphalt015, Concrete042, WoodFine005, Plaster016, MetalPlates006, RoofTiles` 2K -> Export to `Content/CAPSTONE/Megascans/` -> Create Master Material `M_Master_PBR` (`Albedo/Normal/Metal/Rough`) -> Instances `M_Ground_Asphalt` etc.
7. Replace World: In Level, place `SM_Home, SM_School, SM_711, SM_PCShop, SM_BusStop` (Megascans or Asset Store City Sample) at coords above, assign PBR mats, add `BP_Customer` (capsule), `BP_BusStopInteract`, `BP_HomeDesk` with `PCSpawn` + `BP_PCInteract`.
8. Blueprint Port: Create `BP_CAPSTONEGamemode` (GameMode) -> Add `CAPSTONETimeManager`, `WeatherManager`, `PCSystem` as Subobjects. Recreate `WorldBootstrap` logic in `BP_WorldBuilder` (Construction Script: Spawn `SM_Road 60x0.1x6`, `Sidewalk`, `Trees`, `Flood Plane` transparent `0.65`, `Niagara Rain`).
9. Play: `PIE` -> First-Person `EnhancedInput` `WASD/Mouse` (Character `BP_FirstPersonCharacter` from `FirstPerson Template`), `E` interact (LineTrace 300cm), `TAB` Watch (UMG `WBP_Casio`), `SHIFT` sprint, flood slow `0.6x`.
10. Megascans PBR = reality, not Roblox (flat color cubes).

## Unity vs Unreal - Keep Both
- `../UnityProject/` - Already runs `Unity 6000.5.10f1 URP` (fixed `manifest.json`, `activeInputHandler:0`, `UIManager` fallback). Keep for low-end laptops.
- `UnrealProject/` - New for photoreal portfolio (needs RTX, no Web, 5% royalty after $1M). Choose per target: `PC Low-end = Unity`, `PC High-end Trailer = Unreal`.

## Next Steps
After installing Unreal 5.5, tell me and I will generate the 12 PBR master materials + Niagara rain + flood shader via MCP or guide you to import.
