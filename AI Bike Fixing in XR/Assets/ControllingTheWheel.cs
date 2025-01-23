using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ControllingTheWheel : MonoBehaviour
{
    public GameObject targetObject; // The object to control
    public XRGrabInteractable grabInteractable; // The XRGrabInteractable component to enable/disable
    public Transform partToTransform;
    private Vector3 specificLocation = new Vector3(0.471832573f, 0.348604769f, -0.000274003076f); // The specific location to move the object to
    private Quaternion specificOrientation = new Quaternion(-0.552274406f, 0.441580236f, -0.514144599f, 0.485443413f); // The specific orientation to set the object to

    public KeyCode toggleScriptKey = KeyCode.T; // Key to toggle the XRGrabInteractable
    public KeyCode toggleGravityKey = KeyCode.G; // Key to toggle gravity
    public KeyCode moveObjectKey = KeyCode.M; // Key to move the object

    private Rigidbody objectRigidbody;
    // Start is called before the first frame update
    void Start()
    {
        if (targetObject == null)
        {
            Debug.LogError("Target Object is not assigned.");
            return;
        }

        objectRigidbody = targetObject.GetComponent<Rigidbody>();
        if (objectRigidbody == null)
        {
            Debug.LogError("Target Object does not have a Rigidbody component.");
        }

        if (grabInteractable == null)
        {
            grabInteractable = targetObject.GetComponent<XRGrabInteractable>();
            if (grabInteractable == null)
            {
                Debug.LogError("Target Object does not have an XRGrabInteractable component.");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(toggleScriptKey) && grabInteractable != null)
        {
            grabInteractable.enabled = !grabInteractable.enabled;
            Debug.Log($"XRGrabInteractable is now {(grabInteractable.enabled ? "enabled" : "disabled")}.");
        }

        if (Input.GetKeyDown(toggleGravityKey) && objectRigidbody != null)
        {
            objectRigidbody.useGravity = !objectRigidbody.useGravity;
            objectRigidbody.isKinematic = !objectRigidbody.useGravity;
            Debug.Log($"Gravity is now {(objectRigidbody.useGravity ? "enabled" : "disabled")} and isKinematic is now {(objectRigidbody.isKinematic ? "enabled" : "disabled")}.");
        }

        if (Input.GetKeyDown(moveObjectKey))
        {
            partToTransform.rotation = specificOrientation;
            partToTransform.position = new Vector3(1.28f, 0.74f, -1.13f);
            
            Debug.Log($"Object moved to {specificLocation} with orientation {specificOrientation}.");
        }
    }
}
