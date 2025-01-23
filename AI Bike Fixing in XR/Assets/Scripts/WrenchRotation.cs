using UnityEngine;

public class WrenchTailRotation : MonoBehaviour
{
    public Transform screwCenter; // Reference to the screw (center of rotation)
    public float rotationSpeed = 50f; // Speed of rotation in degrees per second

    void Update()
    {
        if (screwCenter != null)
        {
            // Calculate the rotation around the screw
            transform.RotateAround(screwCenter.position, Vector3.forward, rotationSpeed * Time.deltaTime);

            // Adjust the wrench's position to ensure the head stays fixed at the screw
            Vector3 directionToScrew = screwCenter.position - transform.position;
            transform.position = screwCenter.position - directionToScrew.normalized * Vector3.Distance(screwCenter.position, transform.position);
        }
    }
}
