using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    [Header("Interior Lighting")]
    [SerializeField] private GameObject interiorLights;

    private void Awake()
    {
        TurnOffLights();
    }

    public void TurnOnLights()
    {
        interiorLights.SetActive(true);
    }

    public void TurnOffLights()
    {
        interiorLights.SetActive(false);
    }
}