using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public Transform target;

    public float moveSpeed = 15f;
    public float boostMultiplier = 3f;
    public float mouseSensitivity = 0.1f;
    public float zoomSpeed = 20f;

    private float yaw;
    private float pitch;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        FocusOnTarget();
    }

    void Update()
    {
        HandleMovement();
        HandleMouseLook();
        HandleZoom();

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            FocusOnTarget();
        }
    }

    void HandleMovement()
    {
        Vector3 move = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) move += transform.forward;
        if (Keyboard.current.sKey.isPressed) move -= transform.forward;
        if (Keyboard.current.aKey.isPressed) move -= transform.right;
        if (Keyboard.current.dKey.isPressed) move += transform.right;
        if (Keyboard.current.eKey.isPressed) move += transform.up;
        if (Keyboard.current.qKey.isPressed) move -= transform.up;

        float speed = moveSpeed * Time.deltaTime;

        if (Keyboard.current.leftCtrlKey.isPressed)
            speed *= boostMultiplier;

        transform.position += move * speed;
    }

    void HandleMouseLook()
    {
        if (!Keyboard.current.leftShiftKey.isPressed)
        {
            Cursor.lockState = CursorLockMode.None;
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -89f, 89f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    void HandleZoom()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;
        transform.position += transform.forward * scroll * zoomSpeed * Time.deltaTime;
    }

    void FocusOnTarget()
    {
        if (target == null) return;

        LightMaster lm = target.GetComponent<LightMaster>();

        Vector3 center = target.position;

        if (lm != null)
        {
            float size = lm.GetMatrixWorldSize();
            center = target.position + Vector3.one * (size / 2f);
        }

        Vector3 dir = new Vector3(1, 1, -1).normalized;
        float distance = 30f;

        transform.position = center + dir * distance;
        transform.LookAt(center);
    }
}