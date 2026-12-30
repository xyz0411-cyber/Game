using UnityEngine;

public class PlayerSurvival : MonoBehaviour
{
    public float health = 100f;
    public float hunger = 100f;
    public float thirst = 100f;
    public float stamina = 100f;
    public int scrap = 0;
    public int water = 0;
    public int food = 0;
    public int fuel = 0;
    public int medkits = 0;

    private float tick;

    private void Update()
    {
        tick += Time.deltaTime;
        if (tick >= 8f)
        {
            tick = 0f;
            hunger = Mathf.Max(0, hunger - 0.7f);
            thirst = Mathf.Max(0, thirst - 1.1f);
            if (hunger <= 0 || thirst <= 0) health = Mathf.Max(0, health - 1f);
        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) EatFood();
        if (Input.GetKeyDown(KeyCode.Alpha2)) DrinkWater();
        if (Input.GetKeyDown(KeyCode.C)) CraftMedkit();
        if (Input.GetKeyDown(KeyCode.H)) UseMedkit();
    }

    public void AddResource(string type, int amount)
    {
        switch (type)
        {
            case "金屬廢料": scrap += amount; break;
            case "乾淨飲水": water += amount; break;
            case "罐頭食物": food += amount; break;
            case "燃料": fuel += amount; break;
        }
        PrototypeHUD.Notify("物資已加入背包：" + type + " x" + amount);
    }

    public void EatFood()
    {
        if (food <= 0) { PrototypeHUD.Notify("背包沒有食物。"); return; }
        if (hunger >= 100f) { PrototypeHUD.Notify("目前不需要進食。"); return; }
        food--;
        hunger = Mathf.Min(100f, hunger + 28f);
        PrototypeHUD.Notify("使用罐頭食物，飢餓值 +28。");
    }

    public void DrinkWater()
    {
        if (water <= 0) { PrototypeHUD.Notify("背包沒有乾淨飲水。"); return; }
        if (thirst >= 100f) { PrototypeHUD.Notify("目前不需要喝水。"); return; }
        water--;
        thirst = Mathf.Min(100f, thirst + 35f);
        PrototypeHUD.Notify("飲用乾淨飲水，口渴值 +35。");
    }

    public void CraftMedkit()
    {
        if (scrap < 3) { PrototypeHUD.Notify("製作急救包需要 3 個金屬廢料。"); return; }
        scrap -= 3;
        medkits++;
        PrototypeHUD.Notify("製作完成：急救包 x1。");
    }

    public void UseMedkit()
    {
        if (medkits <= 0) { PrototypeHUD.Notify("背包沒有急救包。"); return; }
        if (health >= 100f) { PrototypeHUD.Notify("生命值已滿，不需要使用急救包。"); return; }
        medkits--;
        health = Mathf.Min(100f, health + 40f);
        PrototypeHUD.Notify("使用急救包，生命值 +40。");
    }
}