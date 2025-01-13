using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    public Camera mainCamera; 

    void Start()
    {
        if (!mainCamera)
        {
            mainCamera = Camera.main;
        }
    }

    void Update()
    {
        if (mainCamera != null)
        {
            // Make the object look at the camera
            transform.LookAt(mainCamera.transform);

            // Rotate 180 degrees to face the camera properly
            transform.Rotate(0, 180, 0);
        }
    }
}
