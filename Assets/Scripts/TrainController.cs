using UnityEngine;

public class TrainController : MonoBehaviour
{
    [Header("Train Systems")]
    public float maxSpeed = 12f;
    public float acceleration = 2.4f;
    public float fuel = 40f;
    public float durability = 100f;
    public float Speed => currentSpeed;
    public float Fuel => fuel;
    public float Durability => durability;

    private float currentSpeed;
    private GameObject player;
    private CharacterController characterController;
    private PlayerController playerController;
    private PlayerSurvival survival;
    private Transform playerCamera;
    private float cameraPitch;
    private bool driving;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            characterController = player.GetComponent<CharacterController>();
            playerController = player.GetComponent<PlayerController>();
            survival = player.GetComponent<PlayerSurvival>();
            playerCamera = playerController != null ? playerController.playerCamera : null;
        }
    }

    private void Update()
    {
        if (player == null) return;
        bool mobile = MobileControls.Active;
        if (!driving)
        {
            if ((Input.GetKeyDown(KeyCode.F) || MobileControls.Pressed("train")) &&
                Vector3.Distance(player.transform.position, transform.TransformPoint(new Vector3(0, 0, 8f))) < 4.5f)
                EnterCab();
            if (Vector3.Distance(player.transform.position, transform.position) < 5f)
            {
                if (Input.GetKeyDown(KeyCode.R) || MobileControls.Pressed("repair")) Repair();
                if (Input.GetKeyDown(KeyCode.T) || MobileControls.Pressed("refuel")) Refuel();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.F) || MobileControls.Pressed("train"))
        {
            ExitCab();
            return;
        }

        if (mobile && playerCamera != null)
        {
            Vector2 look = MobileControls.Instance.LookDelta;
            player.transform.Rotate(0, look.x * 0.12f, 0);
            cameraPitch = Mathf.Clamp(cameraPitch + look.y * 0.12f, -65f, 65f);
            playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
        }
        else if (Cursor.lockState == CursorLockMode.Locked && playerCamera != null)
        {
            float mx = Input.GetAxis("Mouse X") * 2f;
            float my = Input.GetAxis("Mouse Y") * 2f;
            player.transform.Rotate(0, mx, 0);
            cameraPitch = Mathf.Clamp(cameraPitch - my, -65f, 65f);
            playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
        }

        float throttle = mobile ? MobileControls.Instance.Move.y :
            (Input.GetKey(KeyCode.W) ? 1f : (Input.GetKey(KeyCode.S) ? -0.55f : 0f));
        if (fuel <= 0f && throttle > 0f) throttle = 0f;
        if (durability <= 0f) throttle = 0f;
        float targetSpeed = throttle >= 0 ? throttle * maxSpeed : throttle * maxSpeed * 0.45f;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
        transform.position += transform.forward * currentSpeed * Time.deltaTime;
        if (Mathf.Abs(currentSpeed) > 0.2f)
        {
            fuel = Mathf.Max(0f, fuel - Mathf.Abs(currentSpeed) * 0.0035f * Time.deltaTime);
            durability = Mathf.Max(0f, durability - Mathf.Abs(currentSpeed) * 0.00025f * Time.deltaTime);
        }
    }

    private void EnterCab()
    {
        if (Mathf.Abs(currentSpeed) > 0.1f) { PrototypeHUD.Notify("請先讓列車停下再進入駕駛室。"); return; }
        driving = true;
        characterController.enabled = false;
        player.transform.SetParent(transform, true);
        player.transform.localPosition = new Vector3(0, 1.15f, 8.15f);
        player.transform.localRotation = Quaternion.identity;
        if (playerController != null) playerController.enabled = false;
        if (!Application.isMobilePlatform) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        PrototypeHUD.Notify("已進入駕駛室：W／左側搖桿前進，F 下車。");
    }

    private void ExitCab()
    {
        driving = false;
        player.transform.SetParent(null, true);
        player.transform.position = transform.TransformPoint(new Vector3(2.8f, 0.1f, 8f));
        player.transform.rotation = transform.rotation;
        if (characterController != null) characterController.enabled = true;
        if (playerController != null) playerController.enabled = true;
        PrototypeHUD.Notify("已離開駕駛室。");
    }

    public void ExitForLoad()
    {
        if (!driving) return;
        driving = false;
        if (player != null)
        {
            player.transform.SetParent(null, true);
            if (characterController != null) characterController.enabled = true;
            if (playerController != null) playerController.enabled = true;
        }
        if (!Application.isMobilePlatform) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    }

    private void Refuel()
    {
        if (survival == null || survival.fuel <= 0) { PrototypeHUD.Notify("沒有備用燃料。請先在地圖搜集燃料罐。"); return; }
        survival.fuel--;
        fuel = Mathf.Min(100f, fuel + 25f);
        PrototypeHUD.Notify("列車補充燃料 +25。");
    }

    private void Repair()
    {
        if (survival == null || survival.scrap < 2) { PrototypeHUD.Notify("維修需要 2 個金屬廢料。"); return; }
        if (durability >= 100f) { PrototypeHUD.Notify("列車目前不需要維修。"); return; }
        survival.scrap -= 2;
        durability = Mathf.Min(100f, durability + 25f);
        PrototypeHUD.Notify("列車維修完成，耐久 +25%。");
    }
}