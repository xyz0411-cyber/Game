using UnityEngine;

public class PrototypeHUD : MonoBehaviour
{
    private static string message = "";
    private static float messageUntil;
    private GUIStyle titleStyle, bodyStyle, smallStyle;

    public static void Notify(string text)
    {
        message = text;
        messageUntil = Time.time + 2.5f;
    }

    private void OnGUI()
    {
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 15 };
            smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            titleStyle.normal.textColor = Color.white;
            bodyStyle.normal.textColor = Color.white;
            smallStyle.normal.textColor = Color.white;
        }

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        var s = player.GetComponent<PlayerSurvival>();
        if (s == null) return;

        GUI.color = new Color(0.04f, 0.06f, 0.08f, 0.78f);
        GUI.Box(new Rect(14, 14, 310, 178), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(28, 22, 280, 30), "LUMIO  |  GLOBAL LAST TRAIN", titleStyle);
        GUI.Label(new Rect(28, 58, 280, 22), $"生命 {s.health:0}   飢餓 {s.hunger:0}   口渴 {s.thirst:0}", bodyStyle);
        GUI.Label(new Rect(28, 86, 280, 22), $"金屬 {s.scrap}   飲水 {s.water}   食物 {s.food}   燃料 {s.fuel}", bodyStyle);
        GUI.Label(new Rect(28, 119, 280, 48), "WASD 移動  |  Shift 奔跑  |  Space 跳躍\nV 切換視角  |  E 搜集附近物資", smallStyle);
        GUI.Label(new Rect(Screen.width - 230, 18, 210, 24), "ALPHA 0.1  |  OFFLINE", bodyStyle);
        if (Time.time < messageUntil)
        {
            GUI.color = new Color(0, 0, 0, 0.8f);
            GUI.Box(new Rect(Screen.width / 2 - 150, Screen.height - 100, 300, 42), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width / 2 - 135, Screen.height - 91, 280, 28), message, bodyStyle);
        }
    }
}