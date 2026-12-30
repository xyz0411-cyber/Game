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
    }
}