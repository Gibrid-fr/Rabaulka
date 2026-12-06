using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public sealed class City1Walker : MonoBehaviour
{
    private const float MinPitch = 25f;
    private const float MaxPitch = 70f;
    private const float LookAhead = 3.5f;
    private static readonly Vector3 FocusHeight = Vector3.up * 1.6f;

    [SerializeField] private Camera viewCamera;
    [SerializeField] private Transform body;
    [SerializeField, Min(0.1f)] private float speed = 5.5f;
    [SerializeField, Min(1f)] private float orbitDistance = 35f;
    [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.18f;

    private CharacterController controller;
    private Vector3 spawnPosition;
    private Vector3 cameraFocus;
    private float orbitYaw;
    private float orbitPitch;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        spawnPosition = transform.position;
        cameraFocus = spawnPosition + FocusHeight;
        if (viewCamera != null)
        {
            Vector3 angles = viewCamera.transform.eulerAngles;
            orbitYaw = angles.y;
            orbitPitch = Mathf.Clamp(Mathf.DeltaAngle(0f, angles.x), MinPitch, MaxPitch);
            PositionCamera();
        }
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (viewCamera != null && mouse != null && mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity;
            orbitYaw = Mathf.Repeat(orbitYaw + delta.x, 360f);
            orbitPitch = Mathf.Clamp(orbitPitch - delta.y, MinPitch, MaxPitch);
        }

        Keyboard keyboard = Keyboard.current;
        float right = keyboard == null ? 0f : keyboard.dKey.ReadValue() - keyboard.aKey.ReadValue();
        float forward = keyboard == null ? 0f : keyboard.wKey.ReadValue() - keyboard.sKey.ReadValue();
        Vector3 input = Vector3.ClampMagnitude(new Vector3(right, 0f, forward), 1f);
        Vector3 move = Quaternion.Euler(0f, orbitYaw, 0f) * input;

        if (body != null && move.sqrMagnitude > 0.001f)
        {
            Quaternion facing = Quaternion.LookRotation(move);
            body.rotation = Quaternion.RotateTowards(body.rotation, facing, 900f * Time.deltaTime);
        }

        verticalSpeed = controller.isGrounded ? -2f : verticalSpeed - 23f * Time.deltaTime;
        Vector3 velocity = move * speed + Vector3.up * verticalSpeed;
        controller.Move(velocity * Time.deltaTime);

        if (transform.position.y < -15f)
        {
            controller.enabled = false;
            transform.position = spawnPosition;
            controller.enabled = true;
            verticalSpeed = 0f;
            cameraFocus = spawnPosition + FocusHeight;
        }
    }

    private void LateUpdate()
    {
        if (viewCamera == null)
            return;

        Vector3 goal = transform.position + FocusHeight;
        cameraFocus = Vector3.Lerp(cameraFocus, goal, 1f - Mathf.Exp(-7f * Time.deltaTime));
        PositionCamera();
    }

    private void PositionCamera()
    {
        Quaternion rotation = Quaternion.Euler(orbitPitch, orbitYaw, 0f);
        Vector3 flatForward = Quaternion.Euler(0f, orbitYaw, 0f) * Vector3.forward;
        Vector3 aim = cameraFocus + flatForward * LookAhead;
        Vector3 position = aim - rotation * Vector3.forward * orbitDistance;
        viewCamera.transform.SetPositionAndRotation(position, rotation);
    }
}
