using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class FormationFollower : MonoBehaviour
{
    [SerializeField] private NavMeshAgent leader;
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 0f, -1.8f);
    [SerializeField, Min(0.05f)] private float repathInterval = 0.2f;
    [SerializeField, Min(0.1f)] private float sampleRadius = 1f;
    [SerializeField, Min(1f)] private float catchUpMultiplier = 1.25f;

    private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private static readonly int IsScared = Animator.StringToHash("IsScared");

    private NavMeshAgent agent;
    private Animator animator;
    private Animator leaderAnimator;
    private NavMeshPath path;
    private NavMeshQueryFilter queryFilter;
    private float nextRepathTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        path = new NavMeshPath();
        queryFilter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        if (leader == null || leader == agent)
        {
            Debug.LogError("Assign a different NavMeshAgent as the formation leader.", this);
            enabled = false;
            return;
        }

        leaderAnimator = leader.GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        nextRepathTime = 0f;
    }

    private void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        if (leader == null || !leader.isActiveAndEnabled || !leader.isOnNavMesh)
        {
            agent.isStopped = true;
            UpdateAnimation();
            return;
        }

        agent.isStopped = false;

        if (Time.time >= nextRepathTime)
        {
            nextRepathTime = Time.time + repathInterval;
            UpdateDestination();
        }

        UpdateAnimation();
    }

    private void UpdateDestination()
    {
        Vector3 leaderGroundPosition = leader.transform.position - Vector3.up * leader.baseOffset;
        Vector3 formationPosition = leaderGroundPosition + leader.transform.rotation * localOffset;
        float distanceToSlot = Vector3.Distance(transform.position - Vector3.up * agent.baseOffset, formationPosition);
        float catchUpSpeed = Mathf.Clamp01(distanceToSlot / Mathf.Max(localOffset.magnitude, 1f));
        agent.speed = leader.speed * Mathf.Lerp(1f, catchUpMultiplier, catchUpSpeed);

        if (!TryFollowPosition(formationPosition) && !TryFollowPosition(leaderGroundPosition))
            agent.ResetPath();
    }

    private bool TryFollowPosition(Vector3 position)
    {
        if (!NavMesh.SamplePosition(position, out NavMeshHit hit, sampleRadius, queryFilter))
            return false;

        if (agent.hasPath && !agent.isPathStale && (agent.destination - hit.position).sqrMagnitude < 0.01f)
            return true;

        if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
            return false;

        return agent.SetPath(path);
    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        animator.SetBool(IsWalking, !agent.isStopped && agent.velocity.sqrMagnitude > 0.01f);
        animator.SetBool(IsScared, leaderAnimator != null && leaderAnimator.GetBool(IsScared));
    }

    private void OnDisable()
    {
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
            agent.ResetPath();

        if (animator != null)
        {
            animator.SetBool(IsWalking, false);
            animator.SetBool(IsScared, false);
        }
    }
}
