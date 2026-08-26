# Materials - PBR Placeholders

At runtime, WorldBootstrap.cs creates materials procedurally:
- Ground: URP/Lit green #4A7A3A
- Road: URP/Lit dark #3A3A3E + yellow lines #C8A82A
- Flood Water: URP/Lit transparent #6BA9D6 65% alpha
- Buildings: Home #D8C3A0, School #F0E6C8, 7-11 white with orange/green/red stripes, PC Shop #1E1E1E + RGB emissive
- Wood Desk: #8D6E4E
- Monitor: #0A0A0A emissive

For good graphics (as in EXAMPLE photos), replace with:
- Download free PBR from Poly Haven, ambientCG, or Unity Asset Store (e.g., "Low Poly City", "Office Pack")
- Assign textures: Albedo, Normal, Roughness/Metallic
- In URP: Lit shader, enable Normal Map

Rain particles: Universal Render Pipeline/Particles/Unlit with soft particles.
Watch: Unlit green #00FF88 for LCD.
