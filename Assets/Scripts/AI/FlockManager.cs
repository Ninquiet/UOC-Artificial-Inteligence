using UnityEngine;

public sealed class FlockManager : MonoBehaviour
{
    [SerializeField] private FlockAgent[] agents;
    [SerializeField] private Transform leader;
    [SerializeField, Min(1f)] private float catchUpMultiplier = 2.2f;
    [SerializeField, Min(0.1f)] private float neighborRadius = 1.3f;
    [SerializeField, Min(0.05f)] private float separationDistance = 0.4f;
    [SerializeField, Min(0.5f)] private float roamingRadius = 2f;
    [SerializeField, Min(0.2f)] private float flightHeight = 0.75f;
    [SerializeField, Min(0f)] private float separationWeight = 1.8f;
    [SerializeField, Min(0f)] private float alignmentWeight = 0.7f;
    [SerializeField, Min(0f)] private float cohesionWeight = 0.6f;
    [SerializeField, Min(0f)] private float returnWeight = 2.5f;

    private void Start()
    {
        if (agents == null || agents.Length == 0)
        {
            Debug.LogError("Assign the insects that belong to this flock.", this);
            enabled = false;
            return;
        }

        for (int i = 0; i < agents.Length; i++)
        {
            if (agents[i] != null)
                agents[i].Initialize(i);
        }
    }

    private void Update()
    {
        Vector3 center = leader != null && leader.gameObject.activeInHierarchy ? leader.position : transform.position;
        foreach (var agent in agents)
        {
            if (agent != null && agent.isActiveAndEnabled)
                agent.SetDirection(CalculateDirection(agent, center));
        }

        foreach (var agent in agents)
        {
            if (agent != null && agent.isActiveAndEnabled)
            {
                float distance = Vector3.Distance(agent.transform.position, center);
                float catchUp = Mathf.Clamp01((distance - roamingRadius * 0.5f) / roamingRadius);
                agent.Move(Time.deltaTime, Mathf.Lerp(1f, catchUpMultiplier, catchUp));
            }
        }
    }

    private Vector3 CalculateDirection(FlockAgent agent, Vector3 center)
    {
        Vector3 position = agent.transform.position;
        Vector3 separation = Vector3.zero;
        Vector3 alignment = Vector3.zero;
        Vector3 groupPosition = Vector3.zero;
        int neighborCount = 0;
        float neighborRadiusSquared = neighborRadius * neighborRadius;
        float separationDistanceSquared = separationDistance * separationDistance;

        foreach (var neighbor in agents)
        {
            if (neighbor == null || neighbor == agent || !neighbor.isActiveAndEnabled)
                continue;

            Vector3 offset = position - neighbor.transform.position;
            float distanceSquared = offset.sqrMagnitude;

            if (distanceSquared > neighborRadiusSquared)
                continue;

            alignment += neighbor.Velocity;
            groupPosition += neighbor.transform.position;
            neighborCount++;

            if (distanceSquared < separationDistanceSquared)
                separation += offset / Mathf.Max(distanceSquared, 0.001f);
        }

        Vector3 direction = agent.Velocity.normalized + separation.normalized * separationWeight;

        if (neighborCount > 0)
        {
            direction += alignment.normalized * alignmentWeight;
            direction += (groupPosition / neighborCount - position).normalized * cohesionWeight;
        }

        Vector3 centerOffset = position - center;
        Vector3 scaledOffset = new Vector3(centerOffset.x / roamingRadius, centerOffset.y / flightHeight, centerOffset.z / roamingRadius);
        float returnStrength = Mathf.Max(0f, scaledOffset.magnitude - 0.4f);
        return direction - scaledOffset * returnStrength * returnWeight;
    }
}
