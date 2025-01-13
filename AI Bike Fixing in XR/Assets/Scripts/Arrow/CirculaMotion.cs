using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CircularMotion : MonoBehaviour
{
    public Transform arrow1; // First arrow
    public Transform arrow2; // Second arrow
    public float rotationSpeed = 50f; // Speed of the arrow rotation

    void Update()
    {
        if (arrow1 != null)
        {
            arrow1.RotateAround(transform.position, Vector3.forward, rotationSpeed * Time.deltaTime);
        }

        if (arrow2 != null)
        {
            arrow2.RotateAround(transform.position, Vector3.forward, rotationSpeed * Time.deltaTime);
        }
    }
}
