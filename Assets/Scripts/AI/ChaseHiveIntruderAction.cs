using System;
using Unity.Behavior;
using Unity.Properties;

[assembly: GeneratePropertyBagsForType(typeof(ChaseHiveIntruderAction))]

[Serializable]
[NodeDescription(name: "Chase Hive Intruder", story: "Chase a guard near the hive", category: "Action/Hive", id: "7b31ac2f06c84345b8bd016a6794c02d")]
public sealed class ChaseHiveIntruderAction : Unity.Behavior.Action
{
    private BeeLeader leader;

    protected override Status OnStart()
    {
        leader = GameObject.GetComponent<BeeLeader>();
        return leader != null && leader.FindTarget() ? Status.Running : Status.Failure;
    }

    protected override Status OnUpdate()
    {
        if (!leader.CanChase())
            return Status.Failure;

        leader.Chase();
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (leader != null)
            leader.ClearTarget();
    }
}
