using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class OrbitCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform pivot;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 0.2f;
    [SerializeField] private float minPitch = 15f;
    [SerializeField] private float maxPitch = 85f;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minDistance = 15f;
    [SerializeField] private float maxDistance = 150f;

    [Header("Smooth Movement")]
    [SerializeField] private float smoothSpeed = 8f;

    private float yaw;
    private float pitch;
    private float distance;

    private float targetYaw;
    private float targetPitch;
    private float targetDistance;

    private float homeYaw;
    private float homePitch;
    private float homeDistance;

    private bool isDragging;
    private Vector3 homeCenter, center, focus;
    private bool fixedView;
    private float originalFov, targetFov, panelOffset;
    private Camera lens;
    public float PanelFraction { get; set; }

    private void Start()
    {
        if (pivot == null)
        {
            Debug.LogError("Camera Pivot is not assigned!");
            enabled = false;
            return;
        }

        lens = GetComponent<Camera>();
        originalFov = targetFov = lens.fieldOfView;
        center = focus = homeCenter = pivot.position;
        Vector3 offset = transform.position - pivot.position;

        distance = offset.magnitude;

        Quaternion rotation =
            Quaternion.LookRotation(-offset);

        yaw = rotation.eulerAngles.y;
        pitch = rotation.eulerAngles.x;

        targetYaw = yaw;
        targetPitch = pitch;
        targetDistance = distance;

        homeYaw = yaw;
        homePitch = pitch;
        homeDistance = Mathf.Max(112, distance);
        distance = targetDistance = homeDistance;
    }

    private void Update()
    {
        if (!fixedView)
        {
            HandleRotation();
            HandleZoom();
        }
    }

    private void HandleRotation()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        if (mouse.leftButton.wasPressedThisFrame)
        {
            isDragging = !IsPointerOverUI();
        }

        if (!mouse.leftButton.isPressed)
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector2 delta = mouse.delta.ReadValue();

            targetYaw += delta.x * rotationSpeed;
            targetPitch -= delta.y * rotationSpeed;

            targetPitch = Mathf.Clamp(
                targetPitch,
                minPitch,
                maxPitch
            );
        }
    }

    private void HandleZoom()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null || IsPointerOverUI())
            return;

        float scroll = mouse.scroll.ReadValue().y;

        if (scroll != 0)
        {
            targetDistance -= Mathf.Sign(scroll) * zoomSpeed;

            targetDistance = Mathf.Clamp(
                targetDistance,
                minDistance,
                maxDistance
            );
        }
    }

    private void LateUpdate()
    {
        float smooth =
            1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);

        yaw = Mathf.LerpAngle(yaw, targetYaw, smooth);

        pitch = Mathf.LerpAngle(
            pitch,
            targetPitch,
            smooth
        );

        distance = Mathf.Lerp(
            distance,
            targetDistance,
            smooth
        );

        Quaternion rotation =
            Quaternion.Euler(pitch, yaw, 0f);

        center = Vector3.Lerp(center, focus, smooth);
        lens.fieldOfView = Mathf.Lerp(lens.fieldOfView,targetFov,smooth);
        panelOffset = Mathf.Lerp(panelOffset,PanelFraction,smooth);
        // Keep the subject centered in the space left of the dashboard.
        float offset = panelOffset * distance * lens.aspect * Mathf.Tan(lens.fieldOfView * Mathf.Deg2Rad / 2);
        Vector3 position = center + rotation * new Vector3(offset,0,-distance);

        transform.SetPositionAndRotation(
            position,
            rotation
        );
    }

    public void ResetCamera()
    {
        fixedView = false;
        targetFov = originalFov;
        focus = homeCenter;
        targetYaw = homeYaw;
        targetPitch = homePitch;
        targetDistance = homeDistance;
    }

    public void Focus(Vector3 point, float degrees, float heading, float radius, bool cctv = false)
    {
        isDragging = false;
        fixedView = cctv;
        focus = point;
        targetYaw = heading;
        targetPitch = degrees;
        targetDistance = radius;
        targetFov = cctv ? 65 : originalFov;
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null &&
               EventSystem.current.IsPointerOverGameObject();
    }
}
