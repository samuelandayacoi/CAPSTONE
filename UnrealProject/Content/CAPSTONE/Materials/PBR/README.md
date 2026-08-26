# PBR Materials - Reality

Create Master Material M_Master_PBR (Lit, PBR Metallic workflow):

- Params: Albedo (sRGB), Normal (BC5 OpenGL), Mask (R=Metallic G=AO B=Detail A=Smoothness), Emissive optional.
- For each Megascans asset: Create Instance M_Ground_Asphalt etc. with textures from Bridge (2K): Asphalt015, Concrete042, WoodFine005, Plaster016, MetalPlates006, RoofTiles, Foliage, Water.
- Water: Transparent 0.65, Smoothness 0.95, Normal ripple panner (Time*0.05), Metallic 0.
- Assign to WorldBuilder meshes.

