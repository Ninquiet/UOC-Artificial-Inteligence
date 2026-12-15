using System;
using Unity.Behavior;
using Unity.Properties;

[assembly: GeneratePropertyBagsForType(typeof(ReturnToHiveAction))]

[Serializable]
[NodeDescription(name: "Return To Hive", story: "Return to the hive", category: "Action/Hive", id: "c781b7cfd73d4ae8bf1095cc601ea91e")]
public sealed class ReturnToHiveAction : Unity.Behavior.Action
{
    private BeeLeader leader;

    protected override Status OnStart()
    {
        leader = GameObject.GetComponent<BeeLeader>();
        return MoveHome();
    }

    protected override Status OnUpdate()
    {
        return MoveHome();
    }

    private Status MoveHome()
    {
        if (leader == null)
            return Status.Failure;

        return leader.ReturnHome() ? Status.Success : Status.Running;
    }
}
