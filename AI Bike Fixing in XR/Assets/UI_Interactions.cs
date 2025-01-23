using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Interactions : MonoBehaviour
{
    [Header("UI Settings")]
    public GameObject uiElement; // The UI element to toggle
    public GameObject uiElement1;
    public GameObject uiElement2;
    public GameObject uiElement3;
    public GameObject uiElement4;
    public GameObject uiElement5;

    [Header("Input Settings")]
    public KeyCode toggleKey = KeyCode.T; // Key to toggle the UI on/off
    public KeyCode positionKey = KeyCode.P; // Key to position the UI in front of the camera

    [Header("Position Settings")]
    public Camera targetCamera; // Camera to position the UI in front of
    public float distanceFromCamera = 2f; // Distance from the camera
    private bool togglestate = false;

    // Start is called before the first frame update
    void Start()
    {
        CheckifExist(uiElement, false);
        CheckifExist(uiElement1, false);
        CheckifExist(uiElement2, false);
        CheckifExist(uiElement3, false);
        CheckifExist(uiElement4, false);
        CheckifExist(uiElement5, false);
        togglestate = false;

        if (targetCamera == null)
        {
            targetCamera = Camera.main; // Default to the main camera
        }
    }

    private void CheckifExist(GameObject go, bool state)
    {
        if (go != null)
        {
            go.SetActive(state); // Ensure the UI starts disabled
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            togglestate = !togglestate; // Toggle the state

            // Update the UI elements' active state based on the new togglestate
            CheckifExist(uiElement, togglestate);
            CheckifExist(uiElement1, togglestate);
            CheckifExist(uiElement2, togglestate);
            CheckifExist(uiElement3, togglestate);
            CheckifExist(uiElement4, togglestate);
            CheckifExist(uiElement5, togglestate);
        }

        // Position the UI in front of the camera
        if (Input.GetKeyDown(positionKey) && uiElement != null && targetCamera != null)
        {
            PositionUIInFrontOfCamera();
        }
    }
    private void PositionUIInFrontOfCamera()
    {
        // Calculate position in front of the camera
        Vector3 cameraForward = targetCamera.transform.forward;
        Vector3 cameraPosition = targetCamera.transform.position;

        Vector3 uiPosition = cameraPosition + cameraForward * distanceFromCamera;

        // Set UI position and rotation to face the camera
        uiElement.transform.position = uiPosition;
        uiElement.transform.rotation = Quaternion.LookRotation(cameraForward, Vector3.up);
    }
}
