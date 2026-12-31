using System.Collections.Generic;
using UnityEngine;

// Runtime touch controls for Android/iOS. No Canvas or EventSystem setup is required.
public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance { get; private set; }
    public static bool Active => Application.isMobilePlatform && Instance != null;
    public Vector2 Move { get; private set; }
    public Vector2 LookDelta { get; private set; }
    private readonly Dictionary<string, int> pressed = new Dictionary<string, int>();
    private readonly HashSet<string> held = new HashSet<string>();
    private GUIStyle buttonStyle;
    private GUIStyle hintStyle;

    public static bool Pressed(string action)\n    {\n        if (!Active || !Instance.pressed.TryGetValue(action, out int frame) || Time.frameCount - frame > 2) return false;\n        Instance.pressed.Remove(action);\n        return true;\n    }
    public static bool Held(string action) => Active && Instance.held.Contains(action);

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        pressed.Clear();
        held.Clear();
        LookDelta = Vector2.zero;
        if (!Application.isMobilePlatform) { Move = Vector2.zero; return; }

        bool moveFound = false;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            Vector2 gui = new Vector2(t.position.x, Screen.height - t.position.y);
            string action = ActionAt(gui);
            if (t.phase == TouchPhase.Began && action != null) pressed[action] = Time.frameCount;
            if (action != null)
            {
                if (t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled) held.Add(action);
                continue;
            }
            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) continue;

            if (gui.x < Screen.width * 0.42f && gui.y > Screen.height * 0.48f)
            {
                Vector2 center = new Vector2(Screen.width * 0.19f, Screen.height * 0.79f);
                Vector2 offset = new Vector2(gui.x - center.x, center.y - gui.y) / (Screen.width * 0.12f);
                Move = Vector2.ClampMagnitude(offset, 1f);
                moveFound = true;
            }
            else if (gui.x > Screen.width * 0.40f)
            {
                LookDelta += t.deltaPosition;
            }
        }
        if (!moveFound) Move = Vector2.zero;
    }

    private string ActionAt(Vector2 p)
    {
        float w = Screen.width, h = Screen.height;
        if (In(p, w - 92, h - 105, 76, 76)) return "jump";
        if (In(p, w - 180, h - 100, 76, 66)) return "sprint";
        if (In(p, w - 95, h - 195, 76, 66)) return "interact";
        if (In(p, w - 180, h - 190, 76, 66)) return "train";
        if (In(p, w - 95, h - 280, 76, 66)) return "view";
        if (In(p, w - 180, h - 280, 76, 66)) return "inventory";
        if (In(p, w - 95, h - 365, 76, 66)) return "food";
        if (In(p, w - 180, h - 365, 76, 66)) return "water";
        if (In(p, w - 95, h - 450, 76, 66)) return "save";
        if (In(p, w - 180, h - 450, 76, 66)) return "load";
        if (In(p, w - 95, h - 535, 76, 66)) return "craft";
        if (In(p, w - 180, h - 535, 76, 66)) return "heal";
        if (In(p, w - 95, h - 620, 76, 66)) return "repair";
        if (In(p, w - 180, h - 620, 76, 66)) return "refuel";
        return null;
    }

    private bool In(Vector2 p, float x, float y, float width, float height)
        => p.x >= x && p.x <= x + width && p.y >= y && p.y <= y + height;

    private void OnGUI()
    {
        if (!Application.isMobilePlatform) return;
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.MiddleCenter };
            hintStyle.normal.textColor = Color.white;
        }
        GUI.color = new Color(1f, 1f, 1f, 0.32f);
        GUI.Box(new Rect(Screen.width * 0.07f, Screen.height * 0.67f, Screen.width * 0.24f, Screen.height * 0.24f), "移動");
        GUI.color = Color.white;
        DrawButton("跳躍", Screen.width - 92, Screen.height - 105);
        DrawButton("奔跑", Screen.width - 180, Screen.height - 100);
        DrawButton("互動 E", Screen.width - 95, Screen.height - 195);
        DrawButton("上下車 F", Screen.width - 180, Screen.height - 190);
        DrawButton("視角 V", Screen.width - 95, Screen.height - 280);
        DrawButton("背包 I", Screen.width - 180, Screen.height - 280);
        DrawButton("食物 1", Screen.width - 95, Screen.height - 365);
        DrawButton("飲水 2", Screen.width - 180, Screen.height - 365);
        DrawButton("存檔", Screen.width - 95, Screen.height - 450);
        DrawButton("讀檔", Screen.width - 180, Screen.height - 450);
        DrawButton("製作 C", Screen.width - 95, Screen.height - 535);
        DrawButton("治療 H", Screen.width - 180, Screen.height - 535);
        DrawButton("維修 R", Screen.width - 95, Screen.height - 620);
        DrawButton("補油 T", Screen.width - 180, Screen.height - 620);
        GUI.color = new Color(1f, 1f, 1f, 0.85f);
        GUI.Label(new Rect(12, Screen.height - 28, 250, 22), "左側移動｜右側滑動轉向", hintStyle);
        GUI.color = Color.white;
    }

    private void DrawButton(string label, float x, float y)
    {
        GUI.color = new Color(0.12f, 0.18f, 0.22f, 0.76f);
        GUI.Box(new Rect(x, y, 76, 66), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(x, y + 19, 76, 28), label, buttonStyle);
    }
}