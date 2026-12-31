using UnityEngine;

public class AlphaBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreatePrototype()
    {
        if (Object.FindObjectOfType<AlphaBootstrap>() != null) return;
        new GameObject("LUMIO_Alpha02_Bootstrap").AddComponent<AlphaBootstrap>();
    }

    private void Start()
    {
        RenderSettings.ambientLight = new Color(0.38f, 0.42f, 0.46f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.48f, 0.52f, 0.55f);
        RenderSettings.fogDensity = 0.006f;
        CreateLighting();
        CreateGround();
        CreateTrain();
        CreateResources();
        CreatePlayer();
        CreateHUD();
        gameObject.AddComponent<LocalSaveSystem>();
    }

    private void CreateLighting()
    {
        var lightGo = new GameObject("Overcast_Directional_Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 0.85f;
        light.color = new Color(0.78f, 0.84f, 0.9f);
        lightGo.transform.rotation = Quaternion.Euler(38f, -32f, 0f);
    }

    private void CreateGround()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Abandoned_Rail_Yard";
        ground.transform.position = new Vector3(0, -0.15f, 0);
        ground.transform.localScale = new Vector3(35, 1, 35);
        ground.GetComponent<Renderer>().material = MakeMaterial(new Color(0.25f, 0.28f, 0.27f));

        for (int i = -12; i <= 12; i++)
        {
            var sleeper = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sleeper.name = "Rail_Sleeper";
            sleeper.transform.position = new Vector3(0, -0.02f, i * 2f);
            sleeper.transform.localScale = new Vector3(2.4f, 0.12f, 0.22f);
            sleeper.GetComponent<Renderer>().material = MakeMaterial(new Color(0.19f, 0.15f, 0.12f));
        }
    }

    private void CreateTrain()
    {
        var root = new GameObject("LUMIO_Train_Root");
        root.transform.position = Vector3.zero;
        CreateTrainPart(root.transform, "Locomotive", new Vector3(0, 1.05f, 8f), new Vector3(3.2f, 2.1f, 4.5f), new Color(0.12f, 0.16f, 0.18f));
        for (int i = 0; i < 3; i++)
        {
            float z = 3.2f - i * 4.2f;
            CreateTrainPart(root.transform, "Carriage_" + (i + 1), new Vector3(0, 1.0f, z), new Vector3(3.0f, 2.0f, 3.8f), new Color(0.28f, 0.29f, 0.28f));
            CreateTrainPart(root.transform, "Carriage_Roof_" + (i + 1), new Vector3(0, 2.12f, z), new Vector3(3.1f, 0.18f, 3.9f), new Color(0.16f, 0.18f, 0.19f));
        }
        for (int side = -1; side <= 1; side += 2)
        {
            var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rail.name = "Rail";
            rail.transform.position = new Vector3(side * 0.85f, 0.05f, 0);
            rail.transform.localScale = new Vector3(0.12f, 0.12f, 500f);
            rail.GetComponent<Renderer>().material = MakeMaterial(new Color(0.22f, 0.23f, 0.24f));
        }
        root.AddComponent<TrainController>();
    }

    private void CreateTrainPart(Transform parent, string name, Vector3 pos, Vector3 scale, Color color)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = pos;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material = MakeMaterial(color);
    }

    private void CreateResources()
    {
        CreateResource("Scrap_Metal", new Vector3(5, 0.65f, 4), new Color(0.48f, 0.43f, 0.34f), "金屬廢料", 2);
        CreateResource("Clean_Water", new Vector3(-5, 0.65f, -3), new Color(0.18f, 0.48f, 0.72f), "乾淨飲水", 1);
        CreateResource("Canned_Food", new Vector3(6, 0.65f, -8), new Color(0.55f, 0.38f, 0.2f), "罐頭食物", 1);
        CreateResource("Fuel_Can", new Vector3(-6, 0.65f, 8), new Color(0.62f, 0.28f, 0.16f), "燃料", 3);
    }

    private void CreateResource(string objectName, Vector3 pos, Color color, string label, int amount)
    {
        var item = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        item.name = objectName;
        item.transform.position = pos;
        item.transform.localScale = new Vector3(0.55f, 0.65f, 0.55f);
        item.GetComponent<Renderer>().material = MakeMaterial(color);
        var node = item.AddComponent<ResourceNode>();
        node.displayName = label;
        node.amount = amount;
    }

    private void CreatePlayer()
    {
        var player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(2, 1.1f, -12);
        var controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.35f;
        player.AddComponent<PlayerSurvival>();
        player.AddComponent<MobileControls>();
        var movement = player.AddComponent<PlayerController>();
        var cameraGo = new GameObject("PlayerCamera");
        cameraGo.tag = "MainCamera";
        cameraGo.transform.SetParent(player.transform);
        cameraGo.transform.localPosition = new Vector3(0, 1.55f, -3.2f);
        cameraGo.transform.localRotation = Quaternion.Euler(12f, 0, 0);
        cameraGo.AddComponent<Camera>();
        cameraGo.AddComponent<AudioListener>();
        movement.playerCamera = cameraGo.transform;
    }

    private void CreateHUD()
    {
        new GameObject("PrototypeHUD").AddComponent<PrototypeHUD>();
    }

    public static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        var mat = new Material(shader);
        mat.color = color;
        return mat;
    }
}