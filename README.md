# IT Working Student Simulator - CAPSTONE

First-Person 3D Unity 6000 URP - IT School Simulator with HTML classes.

## Links
- GitHub: https://github.com/samuelandayacoi/CAPSTONE
- Unity: 6000.5.10f1 URP + Input System

## Game Loop (10min Day)
Home (Potato Laptop) -> Check Weather (Light=Umbrella, Heavy=Raincoat) -> Take Bus (50 PHP, 15m teleport) or Walk 45m -> School Lecture 10:30 (Quiz) / Lab 13:00 (Timed HTML Build 8mins) -> 7/11 Shift 16:00 (Scan minigame +75 PHP) -> Home PC TakeHome -> Sleep

## Features Locked
- Casio Digital Watch (TAB enlarge)
- Heavy Rain 30% -> 60% independent cancel for School/Work at 6AM
- PC Durability/Break -> Repair at PC Shop (300 PHP) -> Upgrade: Fixed -> Budget Desktop -> Dual Monitor + Mech -> Dream RGB (speed x0.7→2.0)
- Late = Grade -5, Walk late vs Bus early tradeoff
- Flood Lv2 slows walk 0.6x without raincoat -> Sick risk

## Opening in Unity Hub
1. Open Unity Hub -> Add -> Select `UnityProject` folder
2. Version 6000.5.10f1 will import (wait for Library generation)
3. Open `Assets/_Project/Scenes/Main` (after Phase 1 build, scenes will be generated)
4. Play

## Concepts (2D mocks vs Unity PBR)
- `concept_fps.png` - FPS street with umbrella/raincoat, flooded road, watch on wrist
- `concept_fps_pc.png` - FPS desk PC Building (matches Example OF 3D GAME.jpg) - CPU/Display/Mainboard/HDD/RAM/Power, C55-DELUXE
- `concept_fps_711.png` - FPS 7/11 counter (matches Example(2).jpeg) - bell, customer, scan

**True Unity graphics = photorealistic PBR** (not the 2D PIL mocks). Uses URP materials, real lighting, VFX rain.

## Scripts Created
- `TimeManager.cs:20` - 10min day, 1.6 game mins per sec, 6AM check
- `WeatherManager.cs:35` - HeavyRain 60% cancel
- `TransportManager.cs:40` - Bus 50PHP/15m vs Walk 45m
- `GameManager.cs:15` - Money/Grades/Energy
- `PCSystem.cs:60` - Tiers & durability
- `WatchUI.cs:80` - Casio HUD
- `FirstPersonController.cs` - WASD + Mouse Look

## Next Steps
See `UnityProject/README_MCP.md` for live connection (free).
