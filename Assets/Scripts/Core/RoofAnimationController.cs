using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.InputSystem;

public class RoofAnimationController : MonoBehaviour
{
    [Header("Timeline Reference")]
    [SerializeField] private PlayableDirector roofDirector;

    [Header("Lighting Reference")]
    [SerializeField] private LightSwitch lightSwitch;

    [Header("Animation Settings")]
    [SerializeField] private float animationSpeed = 1f;

    [Header("Roof Visibility")]
    [SerializeField] private Transform roofControl;

    private Renderer[] roofRenderers;
    private bool isOpening = false;
    private double currentTime = 0;
    public bool IsOpen => currentTime >= roofDirector.duration && isOpening;
    public event System.Action<bool> ViewRequested;

    private void Start()
    {
        if (roofDirector == null ||
            roofControl == null ||
            lightSwitch == null)
        {
            Debug.LogError(
                "Please assign all Roof Animation Controller references!"
            );

            enabled = false;
            return;
        }

        // Get all roof mesh renderers
        roofRenderers =
            roofControl.GetComponentsInChildren<Renderer>(true);

        // Initialize roof in closed position
        roofDirector.time = 0;
        roofDirector.Evaluate();

        // Default exterior view
        SetRoofVisible(true);
        lightSwitch.TurnOffLights();
    }

    private void Update()
    {
        HandleInput();
        UpdateRoofAnimation();
    }

    private void HandleInput()
    {
        if (Keyboard.current == null)
            return;

        // Press I to open roof
        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            OpenRoof();
        }

        // Press H to close roof
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            CloseRoof();
        }
    }

    private void UpdateRoofAnimation()
    {
        double previousTime = currentTime;

        if (isOpening)
        {
            currentTime += Time.deltaTime * animationSpeed;
        }
        else
        {
            currentTime -= Time.deltaTime * animationSpeed;
        }

        // Prevent Timeline from exceeding its limits
        currentTime = System.Math.Clamp(
            currentTime,
            0,
            roofDirector.duration
        );

        if (currentTime != previousTime)
        {
            roofDirector.time = currentTime;
            roofDirector.Evaluate();

            // Hide roof when fully opened
            if (currentTime >= roofDirector.duration)
                SetRoofVisible(false);
            else if (previousTime >= roofDirector.duration)
                SetRoofVisible(true);
        }
    }

    // Controls visibility of all roof meshes
    private void SetRoofVisible(bool visible)
    {
        foreach (Renderer roofRenderer in roofRenderers)
        {
            roofRenderer.enabled = visible;
        }
    }

    // Open roof and enable interior lighting
    public void OpenRoof()
    {
        isOpening = true;
        lightSwitch.TurnOnLights();
        ViewRequested?.Invoke(true);
    }

    // Close roof and disable interior lighting
    public void CloseRoof()
    {
        isOpening = false;
        lightSwitch.TurnOffLights();
        ViewRequested?.Invoke(false);
    }
}
