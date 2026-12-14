
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleFirstPersonController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerCamera;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float gravity = -20f;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float pitchClamp = 85f;

    [Header("Head Bob")]
    [SerializeField] private bool enableHeadBob = true;
    [SerializeField] private float frequency = 1.8f;
    [SerializeField] private float amplitudeY = 0.035f;
    [SerializeField] private float amplitudeX = 0.02f;
    [SerializeField] private float speedToBob = 4f;
    [SerializeField] private float returnSpeed = 10f;
    [SerializeField] private float bobSmooth = 12f;

    private CharacterController controller;

    private float yaw;
    private float pitch;
    private float verticalVelocity;

    private Vector3 cameraStartPosition;
    private float bobTime;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>().transform;

        cameraStartPosition = playerCamera.localPosition;

        yaw = transform.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleLook();
        HandleMovement();
        HandleHeadBob();
    }

    private void HandleLook()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

        yaw += mouseX;
        pitch -= mouseY;

        pitch = Mathf.Clamp(pitch, -pitchClamp, pitchClamp);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        playerCamera.localRotation =
            Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move =
            transform.right * x +
            transform.forward * z;

        move = Vector3.ClampMagnitude(move, 1f);

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity =
            move * moveSpeed +
            Vector3.up * verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleHeadBob()
    {
        if (!enableHeadBob)
            return;

        Vector3 velocity = controller.velocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;

        bool isMoving = speed > 0.1f && controller.isGrounded;

        if (isMoving)
        {
            float intensity = Mathf.Clamp01(
                speed / Mathf.Max(0.01f, speedToBob));

            bobTime += frequency * (2f * Mathf.PI) * Time.deltaTime;

            float offsetY =
                Mathf.Sin(bobTime) * amplitudeY * intensity;

            float offsetX =
                Mathf.Cos(bobTime * 0.5f) * amplitudeX * intensity;

            Vector3 targetPosition = cameraStartPosition +
                new Vector3(offsetX, offsetY, 0f);

            playerCamera.localPosition = Vector3.Lerp(
                playerCamera.localPosition,
                targetPosition,
                bobSmooth * Time.deltaTime);
        }
        else
        {
            bobTime = Mathf.Lerp(
                bobTime, 0f, returnSpeed * Time.deltaTime);

            playerCamera.localPosition = Vector3.Lerp(
                playerCamera.localPosition,
                cameraStartPosition,
                returnSpeed * Time.deltaTime);
        }
    }
}
