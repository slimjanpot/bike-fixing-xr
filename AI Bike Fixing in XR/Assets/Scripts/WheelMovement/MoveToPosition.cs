using UnityEngine;

public class MoveToPosition : MonoBehaviour
{
     // Define positions
    private Vector3 positionA = new Vector3(1.14440915e-07f, -4.76837148e-09f, 1.90734859e-08f);
    private Vector3 positionB = new Vector3(1.09500003f, -0.989000022f, -0.592000008f);

    // Define rotations
    private Quaternion rotationA = new Quaternion(-0.619873583f, -0.00071358867f, 0.206739843f, 0.756977558f);
    private Quaternion rotationB = Quaternion.identity;

    public float moveSpeed = 2f; // Units per second
    public float rotationSpeed = 200f; // Degrees per second

    private bool movingToB = true; // Track movement direction
    private bool isMoving = false; // Track if movement is active

    void Update()
    {
        if (isMoving)
        {
            // Determine target position and rotation
            Vector3 targetPosition = movingToB ? positionB : positionA;
            Quaternion targetRotation = movingToB ? rotationB : rotationA;

            // Move towards the target position
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // Rotate towards the target rotation
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Check if the object has reached the target position and rotation
            if (Vector3.Distance(transform.position, targetPosition) < 0.001f &&
                Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
            {
                // Toggle movement direction
                movingToB = !movingToB;
                isMoving = false; // Stop movement
            }
        }
    }

    // Public method to start the movement
    public void StartMoving()
    {
        isMoving = true;
    }
}
