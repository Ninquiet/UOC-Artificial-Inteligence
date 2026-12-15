using UnityEngine;

public sealed class FlockAgent : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float speed = 1.4f;
    [SerializeField, Min(0.1f)] private float turnSpeed = 4f;
    [SerializeField] private Transform leftWing;
    [SerializeField] private Transform rightWing;

    private const float GoldenAngle = 2.399963f;
    private const float WingSpeed = 35f;
    private const float WingAmplitude = 35f;

    private Vector3 targetDirection;
    private Quaternion leftWingRestRotation;
    private Quaternion rightWingRestRotation;
    private float flightPhase;

    public Vector3 Velocity { get; private set; }

    private void Awake()
    {
        if (leftWing != null)
            leftWingRestRotation = leftWing.localRotation;
        if (rightWing != null)
            rightWingRestRotation = rightWing.localRotation;
    }

    public void Initialize(int index)
    {
        flightPhase = index * GoldenAngle;
        Velocity = new Vector3(Mathf.Cos(flightPhase), Mathf.Sin(flightPhase * 1.7f) * 0.2f, Mathf.Sin(flightPhase)).normalized * speed;
        targetDirection = Velocity.normalized;
    }

    public void SetDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0.001f)
            targetDirection = direction.normalized;
    }

    public void Move(float deltaTime, float speedMultiplier = 1f)
    {
        float targetSpeed = speed * speedMultiplier;
        Velocity = Vector3.RotateTowards(Velocity, targetDirection * targetSpeed, turnSpeed * deltaTime, targetSpeed * deltaTime);
        transform.position += Velocity * deltaTime;

        if (Velocity.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(Velocity, Vector3.up);

        FlapWings();
    }

    public void FlapWings()
    {
        float wingAngle = Mathf.Sin(Time.time * WingSpeed + flightPhase) * WingAmplitude;
        if (leftWing != null)
            leftWing.localRotation = leftWingRestRotation * Quaternion.Euler(0f, 0f, wingAngle);
        if (rightWing != null)
            rightWing.localRotation = rightWingRestRotation * Quaternion.Euler(0f, 0f, -wingAngle);
    }
}
