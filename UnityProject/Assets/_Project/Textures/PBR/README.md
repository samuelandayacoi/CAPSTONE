# PBR Textures - Photoreal (CC0 Free)

Download these 8 packs (2K) to get reality not Roblox/Minecraft:

1. **Ground Asphalt** - polyhaven.com/textures/asphalt_02 + ambientCG Asphalt015
   - Files: Albedo, Normal (OpenGL), Roughness, AO
2. **Sidewalk Concrete** - ambientCG Concrete042
3. **Building Plaster** - ambientCG Plaster016 + Brick 08 for accent
4. **Wood Desk** - ambientCG WoodFine005
5. **Metal PC Shop** - ambientCG MetalPlates006
6. **Roof Tiles** - polyhaven.com roof_tiles_07
7. **Foliage/Tree Bark** - polyhaven.com bark_brown_02 + foliage
8. **HDRI Overcast** - polyhaven.com/hdris kloppenheim_02_4k.hdr (Manila overcast sky)

Import Settings:
- Albedo: sRGB ON, Type Default, Max Size 2048, Compression High
- Normal: sRGB OFF, Type Normal Map, OpenGL, BC5
- MaskMap: sRGB OFF, R=Metallic G=AO B=DetailMask A=Smoothness (invert Roughness)
- Assign to Mats in Assets/_Project/Materials/PBR/ -> _BaseMap, _BumpMap, _MetallicGlossMap

After import, run Menu CAPSTONE -> Create PBR Materials Placeholders -> then drag textures to mats.
Or run SetupPhotorealURP.cs menu to auto-generate URP assets.
