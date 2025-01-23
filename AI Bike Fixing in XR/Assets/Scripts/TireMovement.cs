using UnityEngine;

public class TireMovement : MonoBehaviour
{
    // Original (start) position A
    private Vector3 originalPos = new Vector3(
        1.14440915e-07f,
        -4.76837148e-09f,
        1.90734859e-08f
    );

    // Final (target) position B — we will only use its X and Z
    private Vector3 finalPos = new Vector3(
        0.81099999f,
        0.00100000005f,
        -0.270000011f
    );

    [SerializeField] private float moveDuration = 2f; // How many seconds it takes to go from A to B (or B to A)
    
    // Internal variables
    private float progress = 0f;      // Ranges from 0 -> 1  
    private bool goingForward = true; // True = moving A->B, False = moving B->A

    void Start()
    {
        transform.localPosition = originalPos;
        progress = 0f;
        goingForward = true;
    }

    void Update()
    {
        if (goingForward)
        {
            progress += Time.deltaTime / moveDuration;
            if (progress >= 1f)
            {
                progress = 1f;
                goingForward = false;
            }
        }
        else
        {
            progress -= Time.deltaTime / moveDuration;
            if (progress <= 0f)
            {
                progress = 0f;
                goingForward = true;
            }
        }

        float newX = Mathf.Lerp(originalPos.x, finalPos.x, progress);
        float newZ = Mathf.Lerp(originalPos.z, finalPos.z, progress);

        float lockedY = originalPos.y;

        transform.localPosition = new Vector3(newX, lockedY, newZ);
    }
}
