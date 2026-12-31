using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform playerCamera;
    public float walkSpeed = 4.2f;
    public float sprintSpeed = 6.2f;
    public float mouseSensitivity = 2.0f;
    public float touchLookSensitivity = 0.12f;
    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;
    private bool firstPerson = false;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        bool mobile = MobileControls.Active;
        if (Input.GetKeyDown(KeyCode.V) || MobileControls.Pressed("view")) ToggleView();
        if (!mobile)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            if (Cursor.lockState == CursorLockMode.None && Input.GetMouseButtonDown(0))
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        if (mobile)
        {
            Vector2 look = MobileControls.Instance.LookDelta;
            transform.Rotate(0, look.x * touchLookSensitivity, 0);
            pitch = Mathf.Clamp(pitch + look.y * touchLookSensitivity, -75f, 75f);
            playerCamera.localRotation = Quaternion.Euler(pitch, 0, 0);
        }
        else if (Cursor.lockState == CursorLockMode.Locked)
        {
            float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
            float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
            transform.Rotate(0, mx, 0);
            pitch = Mathf.Clamp(pitch - my, -75f, 75f);
            playerCamera.localRotation = Quaternion.Euler(pitch, 0, 0);
        }

        float x = mobile ? MobileControls.Instance.Move.x : Input.GetAxisRaw("Horizontal");
        float z = mobile ? MobileControls.Instance.Move.y : Input.GetAxisRaw("Vertical");
        Vector3 move = (transform.right * x + transform.forward * z).normalized;
        bool sprinting = mobile ? MobileControls.Held("sprint") : Input.GetKey(KeyCode.LeftShift);
        float speed = sprinting ? sprintSpeed : walkSpeed;
        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        verticalVelocity += Physics.gravity.y * Time.deltaTime;
        bool jump = mobile ? MobileControls.Pressed("jump") : Input.GetButtonDown("Jump");
        if (jump && controller.isGrounded) verticalVelocity = 5.2f;
        controller.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
    }

    private void ToggleView()
    {
        firstPerson = !firstPerson;
        playerCamera.localPosition = firstPerson ? new Vector3(0, 1.58f, 0.08f) : new Vector3(0, 1.55f, -3.2f);
        playerCamera.localRotation = Quaternion.Euler(pitch, 0, 0);
    }
}