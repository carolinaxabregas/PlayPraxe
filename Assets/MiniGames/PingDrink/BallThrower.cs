using UnityEngine;

public class BallThrower : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform throwPoint;
    public Animator handAnimator;
    public LineRenderer line;
    public GameObject heldBall;

    [Header("Aim limits")]
    public float minAngle = 10f;
    public float maxAngle = 80f;
    public float minPower = 5f;
    public float maxPower = 25f;
    public float direction = 1f;      // 1 = throws right, -1 = throws left

    [Header("Feel")]
    public float smoothing = 8f;      // higher = follows the mouse faster, lower = steadier

    [Header("Trace")]
    public int points = 30;
    public float timeStep = 0.05f;
    public float resetDelay = 2f;

    bool canThrow = true;
    float angle, power;
    Vector2 velocity;

    void Start()
    {
        angle = (minAngle + maxAngle) / 2f;
        power = (minPower + maxPower) / 2f;
    }

    void Update()
    {
        if (!canThrow) return;

        // mouse position on screen -> 0..1
        float mx = Mathf.Clamp01(Input.mousePosition.x / Screen.width);
        float my = Mathf.Clamp01(Input.mousePosition.y / Screen.height);

        // map to target values
        float targetAngle = Mathf.Lerp(minAngle, maxAngle, my);
        float targetPower = Mathf.Lerp(minPower, maxPower, mx);

        // smooth so the line doesn't jump
        angle = Mathf.Lerp(angle, targetAngle, smoothing * Time.deltaTime);
        power = Mathf.Lerp(power, targetPower, smoothing * Time.deltaTime);

        float rad = angle * Mathf.Deg2Rad;
        velocity = new Vector2(Mathf.Cos(rad) * direction, Mathf.Sin(rad)) * power;

        DrawTrajectory();

        if (Input.GetKeyDown(KeyCode.Space))
            Throw();
    }

    void DrawTrajectory()
    {
        if (line == null) return;

        float g = Physics2D.gravity.y * ballPrefab.GetComponent<Rigidbody2D>().gravityScale;
        line.positionCount = points;

        for (int i = 0; i < points; i++)
        {
            float t = i * timeStep;
            Vector2 p = (Vector2)throwPoint.position + velocity * t + new Vector2(0, 0.5f * g * t * t);
            line.SetPosition(i, p);
        }
    }

    void Throw()
    {
        canThrow = false;

        if (line != null) line.positionCount = 0;
        if (heldBall != null) heldBall.SetActive(false);
        if (handAnimator != null) handAnimator.SetTrigger("Throw");

        GameObject ball = Instantiate(ballPrefab, throwPoint.position, Quaternion.identity);
        ball.GetComponent<Rigidbody2D>().linearVelocity = velocity; // older Unity: .velocity
        Destroy(ball, resetDelay + 1f);

        Invoke(nameof(ResetThrow), resetDelay);
    }

    void ResetThrow()
    {
        canThrow = true;
        if (heldBall != null) heldBall.SetActive(true);
    }
}