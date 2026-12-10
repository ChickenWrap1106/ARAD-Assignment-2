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
public class ARPlaceCube : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject prefab;

    [Header("Image Tracking")]
    [SerializeField] private ARTrackedImageManager trackedImageManager;

    [Header("UI Rotation")]
    [SerializeField] private Slider rotationSlider;

    private ARRaycastManager aRaycastManager;
    private ARPlaneManager aPlaneManager;

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private GameObject spawnedObject;

    private float initialYRotation;

    private bool imageDetected = false;

    private void Awake()
    {
        aRaycastManager = GetComponent<ARRaycastManager>();
        aPlaneManager = GetComponent<ARPlaneManager>();
    }

    private void Start()
    {
        // Disable plane detection until image is scanned
        aPlaneManager.enabled = false;

        foreach (ARPlane plane in aPlaneManager.trackables)
        {
            plane.gameObject.SetActive(false);
        }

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

        if (trackedImageManager != null)
        {
            trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
        }
    }

    private void OnDisable()
    {
        TouchSimulation.Disable();
        EnhancedTouchSupport.Disable();

        Touch.onFingerDown -= FingerDown;

        if (trackedImageManager != null)
        {
            trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
        }
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        if (imageDetected)
            return;

        foreach (ARTrackedImage image in args.added)
        {
            imageDetected = true;

            aPlaneManager.enabled = true;

            Debug.Log("Image detected. Plane detection enabled.");

            break;
        }
    }

    private void FingerDown(Finger finger)
    {
        // Must scan image first
        if (!imageDetected)
            return;

        if (finger.index != 0)
            return;

        // Allow only one placed object
        if (spawnedObject != null)
            return;

        // Ignore UI touches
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

            initialYRotation =
                spawnedObject.transform.localEulerAngles.y;

            if (rotationSlider != null)
            {
                rotationSlider.value = 0f;
            }
        }
    }

    private void RotateSpawnedObject(float sliderValue)
    {
        if (spawnedObject == null)
            return;

        Vector3 currentRotation =
            spawnedObject.transform.localEulerAngles;

        spawnedObject.transform.localEulerAngles =
            new Vector3(
                currentRotation.x,
                initialYRotation + sliderValue,
                currentRotation.z
            );
    }
}