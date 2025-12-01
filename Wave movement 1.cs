using UnityEngine;

public class Wavemovement1 : MonoBehaviour
{
    public Transform checkpoint1;
    public Transform checkpoint2;
    public float speedToCheckpoint2 = 10f;  // Fast
    public float speedToCheckpoint1 = 2f;   // Slow
    public float speedTransitionSmoothing = 2f;  // How smooth the transition is

    private Transform targetCheckpoint;
    private float currentSpeed;

    void Start()
    {
        targetCheckpoint = checkpoint2;
        currentSpeed = speedToCheckpoint2;
    }

    void Update()
    {
        // Target speed based on direction
        float targetSpeed = (targetCheckpoint == checkpoint2) ? speedToCheckpoint2 : speedToCheckpoint1;

        // Smoothly transition current speed to target speed
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, speedTransitionSmoothing * Time.deltaTime);

        transform.position = Vector2.MoveTowards(transform.position, targetCheckpoint.position, currentSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetCheckpoint.position) < 0.1f)
        {
            if (targetCheckpoint == checkpoint1)
            {
                targetCheckpoint = checkpoint2;
            }
            else
            {
                targetCheckpoint = checkpoint1;
            }
        }
    }
}
