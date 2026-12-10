using UnityEngine;
using UnityEngine.UI;

public class ARSliderRotator : MonoBehaviour
{
    [Header("UI Reference")]
    public Slider rotationSlider;

    // Assign this variable when your placement script instantiates the prefab
    [HideInInspector]
    public GameObject spawnedPrefab;

    private float initialYRotation;

    void Start()
    {
        if (rotationSlider != null)
        {
            // Configure slider for a full 360-degree turn
            rotationSlider.minValue = 0f;
            rotationSlider.maxValue = 360f;
            rotationSlider.value = 0f;

            // Listen for slider movement
            rotationSlider.onValueChanged.AddListener(RotateObject);
        }
    }

    // Call this from your AR placement script right after Instantiate()
    public void SetTargetObject(GameObject newPrefab)
    {
        spawnedPrefab = newPrefab;
        initialYRotation = spawnedPrefab.transform.localEulerAngles.y;
        
        if (rotationSlider != null)
        {
            rotationSlider.value = 0f;
        }
    }

    private void RotateObject(float sliderValue)
    {
        if (spawnedPrefab != null)
        {
            Vector3 currentRotation = spawnedPrefab.transform.localEulerAngles;
            spawnedPrefab.transform.localEulerAngles = new Vector3(
                currentRotation.x,
                initialYRotation + sliderValue,
                currentRotation.z
            );
        }
    }
}
