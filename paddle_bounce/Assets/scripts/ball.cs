using UnityEngine;
using TMPro;

public class collision_detection : MonoBehaviour
{
    private int score;
    private Vector3 startPos;
    public float maxHeight = 6f;

    public GameObject textbox;

    [Header("Launch Settings")]
    public float launchForce = 5f;
    public float horizontalRange = 1f;

    [Header("Speed Scaling")]
    public float speedIncreaseMultiplier = 1.1f;
    public float maxSpeed = 15f;

    [Header("Angle Tweak")]
    public float maxAngleOffset = 8f;   // degrees
    public float minYDirection = 0.3f;  // prevents flat shots

    private Rigidbody rb;

    void Start()
    {
        score = 0;
        startPos = transform.position;
        rb = GetComponent<Rigidbody>();
        // No launch here — ball drops naturally
    }
   

    private void OnCollisionEnter(Collision obj)
    {
        if (obj.gameObject.CompareTag("paddle"))
        {
            score++;
            textbox.GetComponent<TMP_Text>().text = "SCORE: " + score;

            IncreaseSpeedAndTweakAngle();
        }
        else if (obj.gameObject.CompareTag("floor"))
        {
            score = 0;
            textbox.GetComponent<TMP_Text>().text = "SCORE: " + score;

            ResetBall();
        }
    }

    void ResetBall()
    {
        transform.position = startPos;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        LaunchBall();
    }

    void LaunchBall()
    {
        float randomX = Random.Range(-horizontalRange, horizontalRange);
        Vector3 direction = new Vector3(randomX, 1f, 0f).normalized;

        rb.AddForce(direction * launchForce, ForceMode.Impulse);
    }

    void IncreaseSpeedAndTweakAngle()
    {
        float currentSpeed = rb.linearVelocity.magnitude;
        float newSpeed = Mathf.Min(currentSpeed * speedIncreaseMultiplier, maxSpeed);

        float angleOffset = Random.Range(-maxAngleOffset, maxAngleOffset);
        Quaternion rotation = Quaternion.AngleAxis(angleOffset, Vector3.forward);

        Vector3 newDirection = rotation * rb.linearVelocity.normalized;

        // Prevent near-horizontal movement
        if (Mathf.Abs(newDirection.y) < minYDirection)
        {
            newDirection.y = Mathf.Sign(newDirection.y) * minYDirection;
            newDirection.Normalize();
        }

        rb.linearVelocity = newDirection * newSpeed;
    }
}
