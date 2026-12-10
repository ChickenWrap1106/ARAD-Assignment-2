using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem.EnhancedTouch;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Finger = UnityEngine.InputSystem.EnhancedTouch.Finger;

[RequireComponent(typeof(ARRaycastManager), typeof(ARPlaneManager))]
public class ARPlaceandRotate : MonoBehaviour
{
    [SerializeField]
    private GameObject prefab;

    [Header("UI Rotation")]
    [SerializeField]
    private Slider rotationSlider;

    private ARRaycastManager aRaycastManager;
    private ARPlaneManager aPlaneManager;

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private GameObject spawnedObject;
    private float initialYRotation;

    private void Awake()
    {
        aRaycastManager = GetComponent<ARRaycastManager>();
        aPlaneManager = GetComponent<ARPlaneManager>();
    }

    private void Start()
    {
        if (rotationSlider != null)
        {
            rotationSlider.minValue = 0f;
            rotationSlider.maxValue = 360f;
            rotationSlider.value = 0f;
            rotationSlider.onValueChanged.AddListener(RotateSpawnedObject);
        }
    }

    private void OnEnable()
    {
        TouchSimulation.Enable();
        EnhancedTouchSupport.Enable();
        Touch.onFingerDown += FingerDown;
    }

    private void OnDisable()
    {
        TouchSimulation.Disable();
        EnhancedTouchSupport.Disable();
        Touch.onFingerDown -= FingerDown;
    }

    private void FingerDown(Finger finger)
    {
        if (finger.index != 0)
            return;

        // Only allow ONE spawned object
        if (spawnedObject != null)
            return;

        // Prevent spawning when interacting with UI
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(finger.currentTouch.touchId))
        {
            return;
        }

        if (aRaycastManager.Raycast(
                finger.currentTouch.screenPosition,
                hits,
                TrackableType.PlaneWithinPolygon))
        {
            ARRaycastHit hit = hits[0];
            Pose pose = hit.pose;

            GameObject obj = Instantiate(
                prefab,
                pose.position,
                pose.rotation);

            ARPlane plane = aPlaneManager.GetPlane(hit.trackableId);

            if (plane != null &&
                plane.alignment == PlaneAlignment.HorizontalUp)
            {
                Vector3 position = obj.transform.position;
                position.y = 0f;

                Vector3 cameraPosition = Camera.main.transform.position;
                cameraPosition.y = 0f;

                Vector3 direction = cameraPosition - position;

                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation =
                        Quaternion.LookRotation(direction);

                    obj.transform.rotation = targetRotation;
                }
            }

            spawnedObject = obj;
            initialYRotation = spawnedObject.transform.localEulerAngles.y;

            if (rotationSlider != null)
            {
                rotationSlider.value = 0f;
            }
        }
    }

    private void RotateSpawnedObject(float sliderValue)
    {
        if (spawnedObject != null)
        {
            Vector3 currentRotation = spawnedObject.transform.localEulerAngles;

            spawnedObject.transform.localEulerAngles = new Vector3(
                currentRotation.x,
                initialYRotation + sliderValue,
                currentRotation.z
            );
        }
    }
}