using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform playerCamera;
    public float walkSpeed = 4.2f;
    public float sprintSpeed = 6.2f;
    public float mouseSensitivity = 2.0f;
    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;
    private bool firstPerson = false;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.V)) ToggleView();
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
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
            float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
            transform.Rotate(0, mx, 0);
            pitch = Mathf.Clamp(pitch - my, -75f, 75f);
            playerCamera.localRotation = Quaternion.Euler(pitch, 0, 0);
        }

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 move = (transform.right * x + transform.forward * z).normalized;
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        verticalVelocity += Physics.gravity.y * Time.deltaTime;
        if (Input.GetButtonDown("Jump") && controller.isGrounded) verticalVelocity = 5.2f;
        controller.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
    }

    private void ToggleView()
    {
        firstPerson = !firstPerson;
        playerCamera.localPosition = firstPerson ? new Vector3(0, 1.58f, 0.08f) : new Vector3(0, 1.55f, -3.2f);
        playerCamera.localRotation = Quaternion.Euler(pitch, 0, 0);
    }
}