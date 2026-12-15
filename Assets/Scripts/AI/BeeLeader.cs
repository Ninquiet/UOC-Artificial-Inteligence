using UnityEngine;

[RequireComponent(typeof(FlockAgent))]
public sealed class BeeLeader : MonoBehaviour
{
    [SerializeField] private Transform hive;
    [SerializeField] private Transform[] guards;
    [SerializeField, Min(0.5f)] private float detectionRadius = 4f;
    [SerializeField, Min(0.5f)] private float releaseRadius = 6f;
    [SerializeField, Min(0.5f)] private float maximumChaseDistance = 7f;

    [SerializeField, Min(0.1f)] private float orbitRadius = 1.2f;
    [SerializeField, Min(0.1f)] private float orbitSpeed = 1.8f;

    private FlockAgent flight;

    public Transform Target { get; private set; }
    public Vector3 HomePosition => hive.position + Vector3.forward * 0.8f;

    private void Awake()
    {
        flight = GetComponent<FlockAgent>();
        flight.Initialize(12);
    }

    public bool FindTarget()
    {
        Target = null;
        if (hive == null || guards == null)
            return false;

        float nearestDistance = detectionRadius * detectionRadius;
        foreach (var guard in guards)
        {
            if (guard == null || !guard.gameObject.activeInHierarchy)
                continue;

            float distance = HorizontalDistanceSquared(guard.position, hive.position);
            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                Target = guard;
            }
        }
        return Target != null;
    }

    public bool CanChase()
    {
        return hive != null && Target != null && Target.gameObject.activeInHierarchy
            && HorizontalDistanceSquared(Target.position, hive.position) <= releaseRadius * releaseRadius
            && HorizontalDistanceSquared(transform.position, hive.position) < maximumChaseDistance * maximumChaseDistance;
    }

    public void Chase()
    {
        float angle = Time.time * orbitSpeed;
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * orbitRadius;
        Vector3 destination = new Vector3(Target.position.x, hive.position.y, Target.position.z) + offset;
        MoveTo(destination, 0.2f);
    }

    public bool ReturnHome()
    {
        return hive == null || MoveTo(HomePosition, 0.5f);
    }

    public void ClearTarget()
    {
        Target = null;
    }

    private bool MoveTo(Vector3 destination, float stoppingDistance)
    {
        Vector3 direction = destination - transform.position;
        if (direction.sqrMagnitude <= stoppingDistance * stoppingDistance)
        {
            flight.FlapWings();
            return true;
        }

        flight.SetDirection(direction);
        flight.Move(Time.deltaTime);
        return false;
    }

    private static float HorizontalDistanceSquared(Vector3 first, Vector3 second)
    {
        Vector3 offset = first - second;
        offset.y = 0f;
        return offset.sqrMagnitude;
    }
}
