using System;
using System.IO;
using UnityEngine;

[Serializable]
public class LumioSaveData
{
    public int saveVersion = 2;
    public string savedAtUtc;
    public Vector3 playerPosition;
    public Quaternion playerRotation;
    public float health, hunger, thirst, stamina;
    public int scrap, water, food, fuelItems, medkits;
    public bool hasTrain;
    public Vector3 trainPosition;
    public Quaternion trainRotation;
    public float trainFuel, trainDurability;
    public SavedResource[] resources;
}

[Serializable]
public class SavedResource
{
    public string objectName;
    public bool active;
}

public class LocalSaveSystem : MonoBehaviour
{
    private const int CurrentSaveVersion = 2;
    private const float AutosaveInterval = 60f;
    private float autosaveTimer;
    public string SavePath => Path.Combine(Application.persistentDataPath, "lumio-save.json");

    private void Update()
    {
        autosaveTimer += Time.unscaledDeltaTime;
        if (autosaveTimer >= AutosaveInterval) { autosaveTimer = 0f; SaveGame(false); }
        if (Input.GetKeyDown(KeyCode.F5) || MobileControls.Pressed("save")) SaveGame(true);
        if (Input.GetKeyDown(KeyCode.F9) || MobileControls.Pressed("load")) LoadGame();
    }

    public void SaveGame(bool notify = true)
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        var survival = player.GetComponent<PlayerSurvival>();
        if (survival == null) return;
        var data = new LumioSaveData
        {
            savedAtUtc = DateTime.UtcNow.ToString("o"),
            playerPosition = player.transform.position,
            playerRotation = player.transform.rotation,
            health = survival.health, hunger = survival.hunger, thirst = survival.thirst,
            stamina = survival.stamina, scrap = survival.scrap, water = survival.water,
            food = survival.food, fuelItems = survival.fuel, medkits = survival.medkits
        };
        var train = FindObjectOfType<TrainController>();
        if (train != null)
        {
            data.hasTrain = true;
            data.trainPosition = train.transform.position;
            data.trainRotation = train.transform.rotation;
            data.trainFuel = train.fuel;
            data.trainDurability = train.durability;
        }
        var nodes = FindObjectsOfType<ResourceNode>(true);
        data.resources = new SavedResource[nodes.Length];
        for (int i = 0; i < nodes.Length; i++)
            data.resources[i] = new SavedResource { objectName = nodes[i].gameObject.name, active = nodes[i].gameObject.activeSelf };
        try
        {
            var tempPath = SavePath + ".tmp";
            File.WriteAllText(tempPath, JsonUtility.ToJson(data, true));
            if (File.Exists(SavePath)) File.Delete(SavePath);
            File.Move(tempPath, SavePath);
            if (notify) PrototypeHUD.Notify("遊戲已儲存。");
        }
        catch (Exception ex)
        {
            Debug.LogError("LUMIO save failed: " + ex);
            if (notify) PrototypeHUD.Notify("存檔失敗，請查看遊戲記錄。");
        }
    }

    public void LoadGame()
    {
        if (!File.Exists(SavePath)) { PrototypeHUD.Notify("找不到存檔，請先開始新遊戲。"); return; }
        try
        {
            var data = JsonUtility.FromJson<LumioSaveData>(File.ReadAllText(SavePath));
            if (data == null || data.saveVersion != CurrentSaveVersion)
            { PrototypeHUD.Notify("存檔版本不相容，無法讀取。"); return; }
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;
            var train = FindObjectOfType<TrainController>();
            if (train != null) train.ExitForLoad();
            player.transform.SetParent(null, true);
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.transform.position = data.playerPosition;
            player.transform.rotation = data.playerRotation;
            var s = player.GetComponent<PlayerSurvival>();
            if (s != null)
            {
                s.health = data.health; s.hunger = data.hunger; s.thirst = data.thirst; s.stamina = data.stamina;
                s.scrap = data.scrap; s.water = data.water; s.food = data.food; s.fuel = data.fuelItems; s.medkits = data.medkits;
            }
            if (train != null && data.hasTrain)
            {
                train.transform.position = data.trainPosition;
                train.transform.rotation = data.trainRotation;
                train.fuel = data.trainFuel;
                train.durability = data.trainDurability;
            }
            if (data.resources != null)
            {
                var nodes = FindObjectsOfType<ResourceNode>(true);
                foreach (var node in nodes)
                    foreach (var saved in data.resources)
                        if (saved != null && saved.objectName == node.gameObject.name)
                        { node.RestoreActive(saved.active); break; }
            }
            if (cc != null) cc.enabled = true;
            var movement = player.GetComponent<PlayerController>();
            if (movement != null) movement.enabled = true;
            PrototypeHUD.Notify("存檔讀取完成。");
        }
        catch (Exception ex)
        {
            Debug.LogError("LUMIO load failed: " + ex);
            PrototypeHUD.Notify("讀取存檔失敗，存檔可能已損壞。");
        }
    }

    private void OnApplicationPause(bool paused) { if (paused) SaveGame(false); }
    private void OnApplicationQuit() { SaveGame(false); }
}
