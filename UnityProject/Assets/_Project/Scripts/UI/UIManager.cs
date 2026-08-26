using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Runtime UI builder - creates Watch/Casio HUD + Announcement + Interaction prompts
/// without needing pre-made prefabs. Ensures playable immediately.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public Canvas canvas;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI nextText;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI gradeText;
    public TextMeshProUGUI announcementText;
    public TextMeshProUGUI busPrompt;
    public TextMeshProUGUI pcPrompt;

    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
        if (canvas == null) BuildCanvas();
    }

    void BuildCanvas()
    {
        var canvasGO = new GameObject("HUD_Canvas");
        canvasGO.transform.parent = transform;
        canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        // Top Bar
        var topBar = CreatePanel("TopBar", new Vector2(0, 540 - 22), new Vector2(1920, 44), new Color(0.04f, 0.04f, 0.04f), canvasGO.transform);
        AddBorder(topBar, new Color(0, 0.9f, 1f));

        timeText = CreateText("TimeText", "10:24 AM  •  TUE 09/12", new Vector2(-760, 0), new Vector2(320, 30), 18, new Color(0, 1, 0.53f), topBar.transform);
        nextText = CreateText("NextText", "NEXT: Lecture 10:30 (6m)  •  Late -5 Grade", new Vector2(-460, 0), new Vector2(420, 22), 12, Color.white, topBar.transform);
        moneyText = CreateText("MoneyText", "PHP 1,250  Energy 75%", new Vector2(580, 6), new Vector2(300, 16), 14, new Color(1, 0.84f, 0.31f), topBar.transform);
        gradeText = CreateText("GradeText", "GRADES B+ 87%  Late 1/3", new Vector2(840, 0), new Vector2(260, 30), 12, Color.white, topBar.transform);

        // Announcement
        var annPanel = CreatePanel("Announcement", new Vector2(0, 540 - 72), new Vector2(620, 34), new Color(1, 0.96f, 0.61f), canvasGO.transform);
        AddBorder(annPanel, new Color(0.98f, 0.75f, 0.18f));
        announcementText = CreateText("AnnouncementText", "ANNOUNCEMENT 6AM: School OPEN  •  7/11 OPEN  (60% independent)", new Vector2(0, 0), new Vector2(600, 20), 11, new Color(0.36f, 0.25f, 0.21f), annPanel.transform);
        announcementText.alignment = TextAlignmentOptions.Center;

        // Bottom Left - Casio
        var casio = CreatePanel("CasioPanel", new Vector2(-810, -460), new Vector2(240, 100), new Color(0.04f, 0.04f, 0.04f), canvasGO.transform);
        AddBorder(casio, new Color(0.2f, 0.2f, 0.2f));
        var casioInner = CreatePanel("CasioInner", Vector2.zero, new Vector2(210, 70), new Color(0.07f, 0.13f, 0.09f), casio.transform);
        AddBorder(casioInner, new Color(0, 1, 0.53f));
        var casioTime = CreateText("CasioTime", "10:24:37", new Vector2(-40, 12), new Vector2(120, 24), 18, new Color(0, 1, 0.53f), casioInner.transform);
        var casioDate = CreateText("CasioDate", "TUE 09/12", new Vector2(-40, -8), new Vector2(120, 18), 11, new Color(0, 1, 0.53f), casioInner.transform);
        var casioLabel = CreateText("CasioLabel", "CASIO • TAB Phone", new Vector2(40, -6), new Vector2(90, 24), 9, new Color(0.4f, 0.4f, 0.4f), casioInner.transform);

        // Bottom Center - Bus
        var busPanel = CreatePanel("BusPanel", new Vector2(0, -460), new Vector2(420, 90), new Color(0.04f, 0.04f, 0.04f), canvasGO.transform);
        AddBorder(busPanel, new Color(0.33f, 0.33f, 0.33f));
        var busInner = CreatePanel("BusInner", new Vector2(0, 16), new Vector2(400, 40), new Color(0.12f, 0.12f, 0.12f), busPanel.transform);
        AddBorder(busInner, Color.white);
        busPrompt = CreateText("BusPrompt", "[E] TAKE BUS • 50 PHP  Pay+Teleport  15m vs Walk 45m", new Vector2(0, 6), new Vector2(380, 16), 11, Color.white, busInner.transform);
        var busDetail = CreateText("BusDetail", "Walk → 10:45 LATE  |  Bus → 10:15 EARLY", new Vector2(0, -8), new Vector2(380, 14), 10, new Color(0.8f, 0.8f, 0.8f), busInner.transform);
        var gearPanel = CreatePanel("GearPanel", new Vector2(0, -22), new Vector2(400, 22), new Color(0.18f, 0.1f, 0.04f), busPanel.transform);
        AddBorder(gearPanel, new Color(1, 0.44f, 0f));
        var gearText = CreateText("GearText", "Raincoat ✓  Boots ✓  •  Will NOT get Sick", new Vector2(0, 0), new Vector2(380, 16), 10, new Color(1, 0.8f, 0.5f), gearPanel.transform);

        // Bottom Right - Controls
        var ctrl = CreatePanel("Controls", new Vector2(820, -460), new Vector2(260, 100), new Color(0.04f, 0.04f, 0.04f), canvasGO.transform);
        AddBorder(ctrl, new Color(0.2f, 0.2f, 0.2f));
        CreateText("CtrlTitle", "FPS CONTROLS", new Vector2(0, 34), new Vector2(240, 16), 11, Color.white, ctrl.transform);
        CreateText("Ctrl1", "Mouse Look • WASD Move", new Vector2(0, 18), new Vector2(240, 14), 9, new Color(0.66f, 0.66f, 0.66f), ctrl.transform);
        CreateText("Ctrl2", "SHIFT Sprint • E Interact", new Vector2(0, 6), new Vector2(240, 14), 9, new Color(0.66f, 0.66f, 0.66f), ctrl.transform);
        CreateText("Ctrl3", "TAB Watch/Phone • ESC Menu", new Vector2(0, -6), new Vector2(240, 14), 9, new Color(0.66f, 0.66f, 0.66f), ctrl.transform);
        var pcInfo = CreatePanel("PCInfo", new Vector2(0, -30), new Vector2(240, 22), new Color(0.1f, 0.1f, 0.1f), ctrl.transform);
        AddBorder(pcInfo, new Color(0, 0.9f, 1f));
        pcPrompt = CreateText("PCPrompt", "HOME PC: Potato → UPGRADE at PC SHOP", new Vector2(0, 0), new Vector2(230, 14), 9, new Color(0, 0.9f, 1f), pcInfo.transform);

        // Ensure WatchUI also exists
        gameObject.AddComponent<WatchUI>().timeText = timeText;
        var watch = GetComponent<WatchUI>();
        if (watch != null)
        {
            watch.nextText = nextText;
            watch.announcementText = announcementText;
        }
    }

    GameObject CreatePanel(string name, Vector2 anchoredPos, Vector2 size, Color col, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.color = col;
        return go;
    }

    void AddBorder(GameObject go, Color col)
    {
        var outline = go.AddComponent<Outline>();
        outline.effectColor = col;
        outline.effectDistance = new Vector2(1, 1);
    }

    TextMeshProUGUI CreateText(string name, string text, Vector2 pos, Vector2 size, float fontSize, Color col, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = col;
        tmp.alignment = TextAlignmentOptions.Left;
        // Safe font assignment - use TMP Settings default if available, avoid GetBuiltinResource crash
        try
        {
            if (TMP_Settings.defaultFontAsset != null)
                tmp.font = TMP_Settings.defaultFontAsset;
            else
            {
                var loaded = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
                if (loaded != null) tmp.font = loaded;
            }
        }
        catch { /* keep Unity default font */ }
        return tmp;
    }

    void Update()
    {
        if (moneyText != null && GameManager.Instance != null)
            moneyText.text = $"PHP {GameManager.Instance.Money}  Energy {GameManager.Instance.Energy:0}%";
        if (gradeText != null && GameManager.Instance != null)
            gradeText.text = $"GRADES {GameManager.Instance.GetGradeLetter()} {GameManager.Instance.Grades:0}%  Late {GameManager.Instance.lateCount}/3";
        if (busPrompt != null && TransportManager.Instance != null && AcademicManager.Instance != null)
        {
            var next = AcademicManager.Instance.GetNextClass();
            if (next != null)
            {
                string walk = TransportManager.Instance.GetArrivalPrediction(next.startHour, next.startMinute, false);
                string bus = TransportManager.Instance.GetArrivalPrediction(next.startHour, next.startMinute, true);
                busPrompt.text = $"[E] BUS 50PHP {bus} | Walk {walk}";
            }
        }
        if (pcPrompt != null && PCSystem.Instance != null)
        {
            pcPrompt.text = $"HOME PC: {PCSystem.Instance.currentTier}  Dur {PCSystem.Instance.durability:0}%  x{PCSystem.Instance.GetSpeedMultiplier():0.0}";
            if (PCSystem.Instance.isBroken) pcPrompt.color = Color.red;
            else pcPrompt.color = new Color(0, 0.9f, 1f);
        }
    }
}
