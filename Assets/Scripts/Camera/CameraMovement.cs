using UnityEngine;
using Unity.Cinemachine; // Cinemachine 3.x namespace

public class CameraMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float wasdSpeed = 25f;
    [SerializeField] private float dragSpeed = 0.5f;

    [Header("Rotation Settings (90° Steps)")]
    [SerializeField] private float rotationStepAngle = 90f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Map Boundaries (Relative to 0,0,0)")]
    [SerializeField] private float minX = -50f;
    [SerializeField] private float maxX = 50f;
    [SerializeField] private float minZ = -50f;
    [SerializeField] private float maxZ = 50f;

    [Header("Zoom Settings")]
    [SerializeField] private CinemachineFollow cinemachineFollow;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minZoomY = 10f;
    [SerializeField] private float maxZoomY = 50f;
    [SerializeField] private float zoomDamping = 10f;

    private Transform cameraTransform;
    private InputManager subscribedInput;
    private Vector3 baseFollowOffset;
    private float currentYaw;
    private float targetYaw;
    private float targetZoomY;
    private bool isMovementEnabled = true;

    private void Awake()
    {
        currentYaw = 0f;
        targetYaw = 0f;

        if (cinemachineFollow != null)
        {
            baseFollowOffset = cinemachineFollow.FollowOffset;
            targetZoomY = baseFollowOffset.y;
        }
    }

    private void Start()
    {
        if (Camera.main != null)
            cameraTransform = Camera.main.transform;
        else
            cameraTransform = transform;

        if (cinemachineFollow != null && baseFollowOffset == Vector3.zero)
        {
            baseFollowOffset = cinemachineFollow.FollowOffset;
            targetZoomY = baseFollowOffset.y;
        }

        TrySubscribeInput();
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

    public void EnableMovement()
    {
        isMovementEnabled = true;
    }

    public void DisableMovement()
    {
        isMovementEnabled = false;
    }

    public void SetMovementEnabled(bool enabled)
    {
        isMovementEnabled = enabled;
    }

    public void RotateLeft()
    {
        if (!isMovementEnabled) return;
        targetYaw -= rotationStepAngle;
    }

    public void RotateRight()
    {
        if (!isMovementEnabled) return;
        targetYaw += rotationStepAngle;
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

        baseFollowOffset.y = Mathf.Lerp(
            baseFollowOffset.y,
            targetZoomY,
            Time.unscaledDeltaTime * zoomDamping
        );

        Vector3 horizontalOffset = new Vector3(baseFollowOffset.x, 0f, baseFollowOffset.z);
        Vector3 rotatedHorizontal = Quaternion.Euler(0f, currentYaw, 0f) * horizontalOffset;

        cinemachineFollow.FollowOffset = new Vector3(
            rotatedHorizontal.x,
            baseFollowOffset.y,
            rotatedHorizontal.z
        );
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