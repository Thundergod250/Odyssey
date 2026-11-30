using UnityEngine;
using Unity.Cinemachine; 

public class CameraMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float wasdSpeed = 25f;
    [SerializeField] private float dragSpeed = 0.5f;

    [Header("Rotation Settings (90° Steps & ~30–60° Tilt)")]
    [SerializeField] private float rotationStepAngle = 90f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float orbitDistance = 35f;

    [Header("Map Boundaries (Relative to 0,0,0)")]
    [SerializeField] private float minX = -50f;
    [SerializeField] private float maxX = 50f;
    [SerializeField] private float minZ = -50f;
    [SerializeField] private float maxZ = 50f;

    [Header("Zoom Settings")]
    [SerializeField] private CinemachineFollow cinemachineFollow;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minZoomY = 15f;
    [SerializeField] private float maxZoomY = 55f;
    [SerializeField] private float zoomDamping = 10f;

    private Transform cameraTransform;
    private InputManager subscribedInput;
    private float currentYaw;
    private float targetYaw;
    private float currentZoomY;
    private float targetZoomY;
    private bool isMovementEnabled = true;

    private void Awake()
    {
        currentYaw = 0f;
        targetYaw = 0f;

        if (cinemachineFollow != null)
        {
            Vector3 offset = cinemachineFollow.FollowOffset;
            currentZoomY = Mathf.Clamp(offset.y, minZoomY, maxZoomY);
            targetZoomY = currentZoomY;

            float horizMag = new Vector2(offset.x, offset.z).magnitude;
            if (horizMag > 1f)
                orbitDistance = horizMag;
        }
        else
        {
            currentZoomY = Mathf.Clamp((minZoomY + maxZoomY) * 0.5f, minZoomY, maxZoomY);
            targetZoomY = currentZoomY;
        }
    }

    private void Start()
    {
        if (Camera.main != null)
            cameraTransform = Camera.main.transform;
        else
            cameraTransform = transform;

        TrySubscribeInput();
        ApplyFollowOffsetImmediate();
    }

    private void OnEnable()
    {
        TrySubscribeInput();
    }

    private void OnDisable()
    {
        UnsubscribeInput();
    }

    private void OnDestroy()
    {
        UnsubscribeInput();
    }

    private void TrySubscribeInput()
    {
        InputManager manager = GameManager.Instance != null ? GameManager.Instance.InputManager : null;
        if (manager == null || manager == subscribedInput) return;

        UnsubscribeInput();
        subscribedInput = manager;
        subscribedInput.OnRotateLeft.AddListener(RotateLeft);
        subscribedInput.OnRotateRight.AddListener(RotateRight);
    }

    private void UnsubscribeInput()
    {
        if (subscribedInput == null) return;

        subscribedInput.OnRotateLeft.RemoveListener(RotateLeft);
        subscribedInput.OnRotateRight.RemoveListener(RotateRight);
        subscribedInput = null;
    }

    private void Update()
    {
        if (subscribedInput == null)
            TrySubscribeInput();

        if (isMovementEnabled)
        {
            HandleWASDMovement();
            HandleMouseDragMovement();
            HandleRotationAndZoom();
        }

        ClampPosition();
    }

    public bool GetMovementEnabled() => isMovementEnabled;

    public void EnableMovement() => isMovementEnabled = true;

    public void DisableMovement() => isMovementEnabled = false;

    public void SetMovementEnabled(bool enabled) => isMovementEnabled = enabled;

    public void RotateLeft()
    {
        if (!isMovementEnabled) return;
        targetYaw += rotationStepAngle;
        Debug.Log("Rotated Left");
    }

    public void RotateRight()
    {
        if (!isMovementEnabled) return;
        targetYaw -= rotationStepAngle;
        Debug.Log("Rotated Right");
    }

    private void HandleRotationAndZoom()
    {
        if (cinemachineFollow == null) return;

        currentYaw = Mathf.Lerp(currentYaw, targetYaw, Time.unscaledDeltaTime * rotationSpeed);

        if (subscribedInput != null)
        {
            Vector2 scrollInput = subscribedInput.ScrollInput;
            if (scrollInput.y != 0)
            {
                targetZoomY -= Mathf.Sign(scrollInput.y) * zoomSpeed;
                targetZoomY = Mathf.Clamp(targetZoomY, minZoomY, maxZoomY);
            }
        }

        currentZoomY = Mathf.Lerp(currentZoomY, targetZoomY, Time.unscaledDeltaTime * zoomDamping);
        ApplyFollowOffsetImmediate();
    }

    private void ApplyFollowOffsetImmediate()
    {
        if (cinemachineFollow == null) return;

        float safeRadius = Mathf.Max(1f, orbitDistance);
        Vector3 dir = Quaternion.Euler(0f, currentYaw, 0f) * new Vector3(0f, 0f, -safeRadius);
        cinemachineFollow.FollowOffset = new Vector3(dir.x, currentZoomY, dir.z);
    }

    private void HandleWASDMovement()
    {
        if (subscribedInput == null) return;

        Vector2 inputVal = subscribedInput.MoveInput;
        if (inputVal == Vector2.zero) return;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDir = (forward * inputVal.y + right * inputVal.x).normalized;
        transform.position += moveDir * (wasdSpeed * Time.unscaledDeltaTime);
    }

    private void HandleMouseDragMovement()
    {
        if (subscribedInput == null) return;

        if (subscribedInput.IsPanPressed)
        {
            Vector2 mouseDelta = UnityEngine.InputSystem.Mouse.current.delta.ReadValue();

            if (mouseDelta != Vector2.zero)
            {
                Vector3 moveDir = new Vector3(-mouseDelta.x, 0f, -mouseDelta.y);

                Vector3 right = cameraTransform.right;
                Vector3 forward = cameraTransform.forward;
                right.y = 0f;
                forward.y = 0f;
                right.Normalize();
                forward.Normalize();

                Vector3 worldMove = (right * moveDir.x + forward * moveDir.z) * (dragSpeed * Time.unscaledDeltaTime);
                transform.position += worldMove;
            }
        }
    }

    private void ClampPosition()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
    }
}