# VFX - Niagara Rain & Flood

- NS_RainHeavy: Emitter Box 60x60x1 at 0,1800,1200 (cm), 2000 particles, lifetime 1.2, speed 1200 cm/s, size 6, rate 700
- NS_RainLight: Same 900 max, rate 300
- M_Rain: Translucent Unlit, color 0.78,0.88,0.95 alpha 0.7
- Flood Plane: StaticMesh Plane 60x60 at 0,-60,1200, material M_Water_Flood transparent, move Z -60 -> 20 (Lv2) via WeatherManager, hide if no rain.

