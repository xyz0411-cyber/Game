using UnityEngine;

public class PrototypeHUD : MonoBehaviour
{
    private static string message = "";
    private static float messageUntil;
    private GUIStyle titleStyle, bodyStyle, smallStyle;
    private bool inventoryOpen;

    public static void Notify(string text)
    {
        message = text;
        messageUntil = Time.time + 2.5f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I)) inventoryOpen = !inventoryOpen;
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
        var train = FindObjectOfType<TrainController>();

        GUI.color = new Color(0.04f, 0.06f, 0.08f, 0.84f);
        GUI.Box(new Rect(14, 14, 390, 244), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(28, 22, 360, 30), "LUMIO  |  GLOBAL LAST TRAIN", titleStyle);
        GUI.Label(new Rect(28, 58, 360, 22), $"生命 {s.health:0}   飢餓 {s.hunger:0}   口渴 {s.thirst:0}", bodyStyle);
        GUI.Label(new Rect(28, 86, 360, 22), $"金屬 {s.scrap}   飲水 {s.water}   食物 {s.food}   燃料罐 {s.fuel}", bodyStyle);
        GUI.Label(new Rect(28, 114, 360, 22), $"急救包 {s.medkits}", bodyStyle);
        if (train != null)
            GUI.Label(new Rect(28, 144, 360, 22), $"列車速度 {train.Speed:0.0} m/s   燃料 {train.Fuel:0}   耐久 {train.Durability:0}%", bodyStyle);
        GUI.Label(new Rect(28, 178, 365, 68), "WASD 移動 | Shift 奔跑 | Space 跳躍 | V 切換視角\nE 搜集 | F 上下車 | I 背包 | 1 吃食物 | 2 喝水\nC 製作急救包（3 金屬）| H 使用急救包", smallStyle);
        GUI.Label(new Rect(Screen.width - 245, 18, 230, 24), "ALPHA 0.3  |  OFFLINE", bodyStyle);

        if (inventoryOpen)
        {
            GUI.color = new Color(0.02f, 0.04f, 0.06f, 0.94f);
            GUI.Box(new Rect(Screen.width / 2 - 190, Screen.height / 2 - 145, 380, 290), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width / 2 - 165, Screen.height / 2 - 125, 330, 30), "生存背包 / INVENTORY", titleStyle);
            GUI.Label(new Rect(Screen.width / 2 - 165, Screen.height / 2 - 82, 330, 125),
                $"金屬廢料：{s.scrap}\n乾淨飲水：{s.water}\n罐頭食物：{s.food}\n燃料罐：{s.fuel}\n急救包：{s.medkits}", bodyStyle);
            GUI.Label(new Rect(Screen.width / 2 - 165, Screen.height / 2 + 65, 330, 55),
                "快捷鍵：1 食用｜2 飲水｜C 製作急救包\nH 使用急救包｜I 關閉背包", smallStyle);
        }

        if (Time.time < messageUntil)
        {
            GUI.color = new Color(0, 0, 0, 0.82f);
            GUI.Box(new Rect(Screen.width / 2 - 190, Screen.height - 100, 380, 42), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width / 2 - 175, Screen.height - 91, 350, 28), message, bodyStyle);
        }
    }
}