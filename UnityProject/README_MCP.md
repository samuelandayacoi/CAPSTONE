# MCP Unity Connection - Free Live Control

This project supports **live connection** so Muse Spark (opencode) can edit the Unity scene directly.

## Option A - Simple (no MCP, still good graphics)
You already have good graphics without MCP. Just open UnityProject in Unity Hub and Play.

## Option B - Live MCP (Free)
### Prerequisites (all free)
- Unity Hub + Unity 6000.5.10f1 (already installed at /Applications/Unity/Hub/Editor/6000.5.10f1)
- Node.js 24.19.0 (installed)
- No payment required - Personal free if < $100k revenue

### Steps
1. In Unity: `Window -> Package Manager -> + -> Add package from git URL`
   Paste:
   ```
   https://github.com/CoderGamester/mcp-unity.git
   ```
   (Alternative if not found: `https://github.com/bearz-io/unity-mcp.git`)

2. After install, in Unity menu: `Tools -> MCP Unity -> Server Window` -> Click `Start Server` (default port 6400)

3. In Terminal at project root:
   ```bash
   npx mcp-unity --port 6400
   ```
   Keep it running.

4. In opencode: add to `opencode.json` at workspace root (`~/.config/opencode/opencode.json` or `./opencode.json`):
   ```json
   {
     "mcpServers": {
       "unity": {
         "command": "npx",
         "args": ["mcp-unity", "--port", "6400"],
         "env": {}
       }
     }
   }
   ```
   Restart opencode. Then I can call `unity_create_gameobject`, `unity_set_transform`, etc. live.

### Why MCP?
- I can place 3D models, set PBR materials, create rain particles, wire UI live while you watch Editor update.
- Without MCP, I generate files and you manually refresh.

### Verification
After starting MCP server, in Unity Console you should see: `MCP Unity server started on port 6400`.
In opencode, running `mcp/list_tools` should show unity tools.

