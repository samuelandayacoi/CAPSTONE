using UnityEngine;

/// <summary>
/// Procedurally builds the entire FPS world at runtime if scene is empty.
/// Attach to empty GameObject in Main.unity. Ensures playable even without
/// manual scene setup. Creates Home/School/7-11/PCShop/BusStop/Flood/Rain/Player.
/// File: Assets/_Project/Scripts/Managers/WorldBootstrap.cs
/// </summary>
public class WorldBootstrap : MonoBehaviour
{
    [Header("Player")]
    public GameObject playerPrefab; // if null, creates capsule FPS
    public Vector3 playerSpawn = new Vector3(0, 2, -12);

    [Header("World Scale - PBR Photoreal (drag Mats from Assets/_Project/Materials/PBR/)")]
    public Material groundMat; // M_Ground_Asphalt
    public Material roadMat; // M_Road_Asphalt
    public Material waterMat; // M_Water_Flood
    public Material sidewalkMat; // M_Sidewalk_Concrete
    public Material homeMat; // M_Building_HomePlaster
    public Material schoolMat; // M_SchoolWall
    public Material storeMat; // M_711_Store
    public Material pcShopMat; // M_PCShopMetal
    public Material roofMat; // M_Roof_Tiles
    public Material woodMat; // M_WoodDesk
    public Material foliageMat; // M_Foliage
    public Material treeBarkMat; // M_TreeBark

    void Awake()
    {
        EnsureManagers();
    }

    void Start()
    {
        BuildWorldIfEmpty();
        EnsurePlayer();
        Debug.Log("[WorldBootstrap] FPS World ready. 10min day • Bus 50PHP • Raincoat check • PC tiers. Press Play!");
    }

    void EnsureManagers()
    {
        if (FindObjectOfType<TimeManager>() == null)
        {
            var go = new GameObject("==MANAGERS==");
            go.AddComponent<TimeManager>();
            go.AddComponent<WeatherManager>();
            go.AddComponent<GameManager>();
            go.AddComponent<TransportManager>();
            go.AddComponent<AcademicManager>();
            go.AddComponent<PCSystem>();
            go.AddComponent<InventoryManager>();
            var fade = new GameObject("FadeManager");
            fade.transform.parent = go.transform;
            fade.AddComponent<FadeManager>();
            // Don't destroy
            DontDestroyOnLoad(go);
        }
    }

    void BuildWorldIfEmpty()
    {
        if (GameObject.Find("Ground") != null) return; // already has world

        // Ground - PBR if assigned, else flat fallback (not Roblox)
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0, 0, 12);
        ground.transform.localScale = new Vector3(6, 1, 6);
        var groundR = ground.GetComponent<Renderer>();
        if (groundR != null)
        {
            Material m = groundMat != null ? groundMat : Resources.Load<Material>("Materials/PBR/M_Ground_Asphalt");
            if (m != null) groundR.material = m;
            else { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color = new Color(0.30f, 0.60f, 0.32f); groundR.material = m; }
            // Fix tiling for realism
            if (groundR.material.HasProperty("_BaseMap")) groundR.material.SetTextureScale("_BaseMap", new Vector2(8, 8));
        }

        // Road H
        CreateRoad(new Vector3(0, 0.02f, 10), new Vector3(60, 0.1f, 6), "Road_H");
        // Road V
        CreateRoad(new Vector3(0, 0.02f, 12), new Vector3(6, 0.1f, 60), "Road_V");
        // Sidewalks
        CreateBox(new Vector3(-8, 0.05f, 12), new Vector3(4, 0.2f, 60), new Color(0.42f, 0.42f, 0.43f), "Sidewalk_L");
        CreateBox(new Vector3(8, 0.05f, 12), new Vector3(4, 0.2f, 60), new Color(0.42f, 0.42f, 0.43f), "Sidewalk_R");

        // Flood Water Plane (PBR water, hidden initially)
        var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
        water.name = "FloodWater";
        water.transform.position = new Vector3(0, -0.6f, 12);
        water.transform.localScale = new Vector3(6, 1, 6);
        var wr = water.GetComponent<Renderer>();
        if (wr != null)
        {
            Material wm = waterMat != null ? waterMat : Resources.Load<Material>("Materials/PBR/M_Water_Flood");
            if (wm != null) wr.material = wm;
            else
            {
                wm = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                wm.color = new Color(0.42f, 0.66f, 0.84f, 0.65f);
                wm.SetFloat("_Surface", 1);
                wm.SetFloat("_Blend", 0);
                // Photoreal: high smoothness + metallic 0 for water
                if (wm.HasProperty("_Smoothness")) wm.SetFloat("_Smoothness", 0.95f);
                if (wm.HasProperty("_Metallic")) wm.SetFloat("_Metallic", 0f);
                wr.material = wm;
            }
        }
        water.SetActive(false);
        var weather = FindObjectOfType<WeatherManager>();
        if (weather != null) weather.floodWaterPlane = water;

        // Buildings
        CreateBuilding(new Vector3(-20, 0, 8), new Vector3(8, 5, 8), new Color(0.85f, 0.76f, 0.63f), "HOME", "HOME");
        CreateBuilding(new Vector3(-8, 0, 22), new Vector3(10, 7, 9), new Color(0.94f, 0.90f, 0.78f), "SCHOOL", "SCHOOL");
        CreateBuilding(new Vector3(14, 0, 20), new Vector3(9, 6, 8), Color.white, "7-ELEVEN", "WORK");
        CreateBuilding(new Vector3(22, 0, 10), new Vector3(7, 5, 7), new Color(0.12f, 0.12f, 0.12f), "PC SHOP", "PCSHOP");

        // Roof colors
        // 7-11 stripes via child cubes
        var work = GameObject.Find("WORK");
        if (work != null)
        {
            CreateBox(work.transform.position + new Vector3(0, 3.2f, 0), new Vector3(9.2f, 0.4f, 8.2f), new Color(1f, 0.44f, 0f), "WorkStripeOrange");
            CreateBox(work.transform.position + new Vector3(0, 3.0f, 0), new Vector3(9.2f, 0.15f, 8.2f), new Color(0.18f, 0.49f, 0.20f), "WorkStripeGreen");
            CreateBox(work.transform.position + new Vector3(0, 2.85f, 0), new Vector3(9.2f, 0.15f, 8.2f), new Color(0.83f, 0.18f, 0.18f), "WorkStripeRed");
        }

        // Bus Stop
        var busStop = CreateBox(new Vector3(5, 0, 5), new Vector3(1.2f, 2.5f, 1.2f), new Color(0.18f, 0.49f, 0.20f), "BusStop");
        busStop.AddComponent<BusStopInteract>().destination = GameObject.Find("SCHOOL")?.transform;
        // Add trigger
        var busCollider = busStop.GetComponent<Collider>();
        if (busCollider != null) busCollider.isTrigger = true;
        // Sign
        var sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sign.name = "BusSign";
        sign.transform.position = busStop.transform.position + new Vector3(0, 1.2f, 0);
        sign.transform.localScale = new Vector3(1.4f, 0.8f, 0.1f);
        var sr = sign.GetComponent<Renderer>(); if (sr!=null){ var m=new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color=Color.white; sr.material=m; }
        sign.transform.parent = busStop.transform;

        // Home Desk (PC interaction)
        var desk = CreateBox(new Vector3(-20, 0.6f, 9), new Vector3(3, 0.15f, 1.8f), new Color(0.56f, 0.36f, 0.22f), "HomeDesk");
        var pcPoint = new GameObject("PCSpawn");
        pcPoint.transform.position = desk.transform.position + new Vector3(0, 0.5f, 0);
        pcPoint.transform.parent = desk.transform;
        var pcSys = FindObjectOfType<PCSystem>();
        if (pcSys != null) pcSys.pcSpawnPoint = pcPoint.transform;
        // Add PC interact trigger
        desk.AddComponent<BoxCollider>().isTrigger = true;
        desk.AddComponent<PCInteract>();
        // Monitor cube
        var monitor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        monitor.name = "Monitor";
        monitor.transform.position = desk.transform.position + new Vector3(0.6f, 0.6f, 0);
        monitor.transform.localScale = new Vector3(0.9f, 0.6f, 0.15f);
        var mr = monitor.GetComponent<Renderer>(); if(mr!=null){ var m=new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color=new Color(0.08f,0.08f,0.08f); mr.material=m; }
        // Screen glow
        var screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
        screen.name = "Screen";
        screen.transform.position = monitor.transform.position + new Vector3(0, 0, 0.08f);
        screen.transform.localScale = new Vector3(0.82f, 0.5f, 0.02f);
        var scr = screen.GetComponent<Renderer>(); if(scr!=null){ var m=new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.color=new Color(0.06f,0.06f,0.06f); if(m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", m.color); scr.material=m; }
        screen.transform.parent = monitor.transform;

        // Counter for 7-11
        var counter = CreateBox(new Vector3(14, 0.8f, 18), new Vector3(4, 1.0f, 1.5f), new Color(0.26f,0.26f,0.26f), "Counter711");
        counter.AddComponent<BoxCollider>().isTrigger = true;
        // bell
        var bell = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bell.name = "Bell";
        bell.transform.position = counter.transform.position + new Vector3(-1.1f, 0.6f, 0);
        bell.transform.localScale = new Vector3(0.35f, 0.25f, 0.35f);
        var br = bell.GetComponent<Renderer>(); if(br!=null){ var m=new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color=new Color(1f,0.84f,0.31f); br.material=m; }
        bell.transform.parent = counter.transform;
        // Customer spawn point
        var customerPoint = new GameObject("CustomerSpawn");
        customerPoint.transform.position = counter.transform.position + new Vector3(0, 1f, -2f);
        customerPoint.transform.parent = counter.transform;

        // Light & Sun
        var sun = new GameObject("DirectionalLight");
        var light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.95f, 0.85f);
        light.intensity = 1.2f;
        light.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);

        // Ambient
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
        RenderSettings.ambientIntensity = 1.1f;

        // Rain particles (simple)
        var rainGO = new GameObject("RainParticles");
        var ps = rainGO.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 1.2f;
        main.startSpeed = 12f;
        main.startSize = 0.06f;
        main.maxParticles = 2000;
        var emission = ps.emission; emission.rateOverTime = 700;
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(60, 1, 60);
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        // Material for rain
        var rainMat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        rainMat.color = new Color(0.78f, 0.88f, 0.95f, 0.7f);
        renderer.material = rainMat;
        rainGO.transform.position = new Vector3(0, 18, 12);
        ps.Stop();
        if (weather != null)
        {
            weather.rainParticlesHeavy = rainGO;
            // Light rain variant is same with lower emission
            var lightGO = Instantiate(rainGO, rainGO.transform.position, Quaternion.identity);
            lightGO.name = "RainLight";
            var lps = lightGO.GetComponent<ParticleSystem>();
            var le = lps.main; le.maxParticles = 900;
            var lem = lps.emission; lem.rateOverTime = 300;
            lps.Stop();
            weather.rainParticlesLight = lightGO;
        }

        // Trees
        CreateTree(new Vector3(-16, 0, 5));
        CreateTree(new Vector3(-24, 0, 6));

        Debug.Log("[WorldBootstrap] Built procedural FPS world: Home, School, 7-11, PCShop, BusStop, Flood, Rain");
    }

    void CreateRoad(Vector3 pos, Vector3 scale, string name)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        if (r != null)
        {
            Material m = roadMat != null ? roadMat : Resources.Load<Material>("Materials/PBR/M_Road_Asphalt");
            if (m != null) r.material = m;
            else { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color = new Color(0.23f, 0.23f, 0.24f); r.material = m; }
        }
    }

    GameObject CreateBox(Vector3 pos, Vector3 scale, Color col, string name)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        if (r != null)
        {
            Material m = null;
            // Try PBR by name for reality (not flat Roblox)
            if (name.Contains("Sidewalk") && sidewalkMat != null) m = sidewalkMat;
            else if (name.Contains("Sidewalk")) m = Resources.Load<Material>("Materials/PBR/M_Sidewalk_Concrete");
            else if (name.Contains("Desk") && woodMat != null) m = woodMat;
            else if (name.Contains("Desk")) m = Resources.Load<Material>("Materials/PBR/M_WoodDesk");
            if (m != null) r.material = m;
            else { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color = col; r.material = m; }
        }
        return go;
    }

    GameObject CreateBuilding(Vector3 pos, Vector3 scale, Color col, string label, string name)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos + new Vector3(0, scale.y / 2f, 0);
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        if (r != null)
        {
            Material m = null;
            if (name == "HOME" && homeMat != null) m = homeMat;
            else if (name == "HOME") m = Resources.Load<Material>("Materials/PBR/M_Building_HomePlaster");
            else if (name == "SCHOOL" && schoolMat != null) m = schoolMat;
            else if (name == "SCHOOL") m = Resources.Load<Material>("Materials/PBR/M_SchoolWall");
            else if (name == "WORK" && storeMat != null) m = storeMat;
            else if (name == "WORK") m = Resources.Load<Material>("Materials/PBR/M_711_Store");
            else if (name == "PCSHOP" && pcShopMat != null) m = pcShopMat;
            else if (name == "PCSHOP") m = Resources.Load<Material>("Materials/PBR/M_PCShopMetal");
            if (m != null) r.material = m;
            else { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color = col; r.material = m; }
        }
        // Windows (simple emissive quads)
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                var win = GameObject.CreatePrimitive(PrimitiveType.Cube);
                win.name = "Window";
                win.transform.position = go.transform.position + new Vector3(-scale.x * 0.3f + j * scale.x * 0.3f, -scale.y * 0.2f + i * 1.6f, scale.z * 0.51f);
                win.transform.localScale = new Vector3(1.2f, 1.1f, 0.05f);
                win.transform.parent = go.transform;
                var wr = win.GetComponent<Renderer>();
                if (wr != null)
                {
                    Material wm = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                    wm.color = new Color(1f, 0.97f, 0.69f);
                    // emissive
                    if (wm.HasProperty("_EmissionColor")) wm.SetColor("_EmissionColor", new Color(1f, 0.95f, 0.6f) * 0.6f);
                    wr.material = wm;
                }
            }
        }
        // Roof
        var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "Roof";
        roof.transform.position = go.transform.position + new Vector3(0, scale.y / 2f + 0.25f, 0);
        roof.transform.localScale = new Vector3(scale.x + 0.4f, 0.5f, scale.z + 0.4f);
        var rr = roof.GetComponent<Renderer>();
        if (rr != null)
        {
            Color roofCol = name == "WORK" ? new Color(1f, 0.44f, 0f) : (name == "HOME" ? new Color(0.66f, 0.35f, 0.22f) : new Color(0.50f, 0.64f, 0.77f));
            if (name == "PCSHOP") roofCol = new Color(0.15f, 0.15f, 0.15f);
            Material rm = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            rm.color = roofCol;
            rr.material = rm;
        }
        roof.transform.parent = go.transform;

        // Sign
        var sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sign.name = "Sign";
        sign.transform.position = go.transform.position + new Vector3(0, scale.y * 0.35f, scale.z * 0.55f);
        sign.transform.localScale = new Vector3(scale.x * 0.7f, 0.6f, 0.05f);
        var sR = sign.GetComponent<Renderer>();
        if (sR != null) { Material sm = new Material(Shader.Find("Universal Render Pipeline/Lit")); sm.color = Color.white; sR.material = sm; }
        sign.transform.parent = go.transform;

        // Trigger for interaction
        var colider = go.GetComponent<Collider>();
        if (colider != null) colider.isTrigger = false;
        // Add building interact if school
        if (name == "SCHOOL")
        {
            var trigger = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trigger.name = "SchoolDoorTrigger";
            trigger.transform.position = go.transform.position + new Vector3(0, -scale.y * 0.35f, scale.z * 0.6f);
            trigger.transform.localScale = new Vector3(1.8f, 2.0f, 0.4f);
            var tr = trigger.GetComponent<Renderer>(); if (tr != null) tr.enabled = false;
            Destroy(trigger.GetComponent<Collider>());
            var bc = trigger.AddComponent<BoxCollider>(); bc.isTrigger = true;
            trigger.AddComponent<SchoolDoorInteract>();
        }

        return go;
    }

    void CreateTree(Vector3 pos)
    {
        var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.position = pos + new Vector3(0, 1.5f, 0);
        trunk.transform.localScale = new Vector3(0.4f, 1.5f, 0.4f);
        var tr = trunk.GetComponent<Renderer>(); if (tr != null) {
            Material m = treeBarkMat != null ? treeBarkMat : Resources.Load<Material>("Materials/PBR/M_TreeBark");
            if (m != null) tr.material = m;
            else { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color = new Color(0.29f, 0.18f, 0.09f); tr.material = m; }
        }
        var foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        foliage.name = "Foliage";
        foliage.transform.position = pos + new Vector3(0, 3.4f, 0);
        foliage.transform.localScale = new Vector3(2.2f, 2.2f, 2.2f);
        var fr = foliage.GetComponent<Renderer>(); if (fr != null) {
            Material m = foliageMat != null ? foliageMat : Resources.Load<Material>("Materials/PBR/M_Foliage");
            if (m != null) fr.material = m;
            else { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color = new Color(0.18f, 0.49f, 0.20f); fr.material = m; }
        }
    }

    void EnsurePlayer()
    {
        if (FindObjectOfType<FirstPersonController>() != null) return;
        GameObject player;
        if (playerPrefab != null)
        {
            player = Instantiate(playerPrefab, playerSpawn, Quaternion.identity);
        }
        else
        {
            player = new GameObject("Player");
            player.transform.position = playerSpawn;
            player.AddComponent<CharacterController>().height = 1.8f;
            player.AddComponent<FirstPersonController>();
            // Camera
            var camGO = new GameObject("MainCamera");
            camGO.transform.parent = player.transform;
            camGO.transform.localPosition = new Vector3(0, 0.9f, 0);
            var cam = camGO.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.fieldOfView = 75;
            // Assign to controller
            var fpc = player.GetComponent<FirstPersonController>();
            fpc.cameraTransform = camGO.transform;
            fpc.controller = player.GetComponent<CharacterController>();
            // Wrist watch visual (cube + text?)
            var watch = GameObject.CreatePrimitive(PrimitiveType.Cube);
            watch.name = "WristWatch";
            watch.transform.parent = camGO.transform;
            watch.transform.localPosition = new Vector3(0.28f, -0.22f, 0.45f);
            watch.transform.localScale = new Vector3(0.07f, 0.04f, 0.015f);
            var wr = watch.GetComponent<Renderer>(); if (wr != null) { Material m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color = Color.black; wr.material = m; }
            // Screen green
            var screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
            screen.name = "WatchScreen";
            screen.transform.parent = watch.transform;
            screen.transform.localPosition = new Vector3(0, 0, 0.6f);
            screen.transform.localScale = new Vector3(0.85f, 0.6f, 0.3f);
            var sr = screen.GetComponent<Renderer>(); if (sr != null) { Material m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.color = new Color(0.06f, 0.18f, 0.12f); if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", new Color(0.05f, 0.35f, 0.15f)); sr.material = m; }
        }
        Debug.Log("[WorldBootstrap] Player spawned at " + playerSpawn);
    }
}

public class SchoolDoorInteract : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<FirstPersonController>() != null)
        {
            AcademicManager.Instance?.TryAttendClass();
        }
    }
}
