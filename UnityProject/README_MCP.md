# MCP Unity Live Connection - FREE (requires Unity Hub)

## Prereqs (all free, already installed)
- Unity Hub + Unity 6000.5.10f1 at /Applications/Unity/Hub/Editor/6000.5.10f1 (installed ✓)
- Node.js 24.19.0 / npm 11.17.0 (installed ✓)
- Unity Personal < $100k = free, Node = free

## Correct Packages (verified)
- Unity Package (Editor): `https://github.com/CoderGamester/mcp-unity.git`  (com.gamelovers.mcp-unity v1.4.0, MIT)
- NPM Server: `unity-mcp@1.1.0` (npmjs, by artmann) -> run via `npx -y unity-mcp`

## Steps (after opening UnityProject in Hub)

1. **Install MCP in Unity:**
   `Window -> Package Manager -> + -> Add package from git URL`
   Paste:
   ```
   https://github.com/CoderGamester/mcp-unity.git
   ```
   Wait for import. Menu `Tools -> MCP Unity` should appear.

2. **Start MCP Server in Unity:**
   `Tools -> MCP Unity -> Server Window` -> Click `Start` (default port 6400, check console: `MCP Unity server started on port 6400`)

3. **Start NPM bridge (keep terminal open):**
   ```bash
   npx -y unity-mcp
   # or if behind proxy: npm i -g unity-mcp && unity-mcp
   ```

4. **Connect opencode:**
   `opencode.json` already has:
   ```json
   "mcpServers": { "unity": { "command": "npx", "args": ["-y", "unity-mcp"] } }
   ```
   Restart opencode. Run `mcp/list_tools` -> should show 20+ unity tools (create_gameobject, set_transform, etc.)

## Without MCP (still good graphics)
You don't need MCP for good graphics. Unity URP renders photorealistic PBR anyway. MCP just lets me edit scene live. If you skip MCP, I still scaffold files and you Play.

## Troubleshooting
- If `npx unity-mcp` 404, use `npm i -g unity-mcp` then `unity-mcp`
- If port 6400 busy, change in Unity MCP Window to 6401 and update opencode.json args: `["-y","unity-mcp","--port","6401"]`
- Check Node: `node -v` should be >=18

