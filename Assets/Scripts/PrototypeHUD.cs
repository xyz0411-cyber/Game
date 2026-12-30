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
        var train = FindObjectOfType<TrainController>();

        GUI.color = new Color(0.04f, 0.06f, 0.08f, 0.82f);
        GUI.Box(new Rect(14, 14, 360, 214), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(28, 22, 330, 30), "LUMIO  |  GLOBAL LAST TRAIN", titleStyle);
        GUI.Label(new Rect(28, 58, 340, 22), $"生命 {s.health:0}   飢餓 {s.hunger:0}   口渴 {s.thirst:0}", bodyStyle);
        GUI.Label(new Rect(28, 86, 340, 22), $"金屬 {s.scrap}   飲水 {s.water}   食物 {s.food}   燃料罐 {s.fuel}", bodyStyle);
        if (train != null)
            GUI.Label(new Rect(28, 116, 340, 22), $"列車速度 {train.Speed:0.0} m/s   燃料 {train.Fuel:0}   耐久 {train.Durability:0}%", bodyStyle);
        GUI.Label(new Rect(28, 151, 340, 58), "WASD 移動  |  Shift 奔跑  |  Space 跳躍\nV 切換視角  |  E 搜集物資  |  F 上下車\n列車駕駛：W 加速 / S 減速；T 補充燃料", smallStyle);
        GUI.Label(new Rect(Screen.width - 245, 18, 230, 24), "ALPHA 0.2  |  OFFLINE", bodyStyle);
        if (Time.time < messageUntil)
        {
            GUI.color = new Color(0, 0, 0, 0.8f);
            GUI.Box(new Rect(Screen.width / 2 - 180, Screen.height - 100, 360, 42), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width / 2 - 165, Screen.height - 91, 330, 28), message, bodyStyle);
        }
    }
}