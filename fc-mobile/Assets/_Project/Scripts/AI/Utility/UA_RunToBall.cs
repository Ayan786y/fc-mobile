using UnityEngine;

public class UA_RunToBall : UtilityAction
{
    public override float Score() {
        if (bb == null) return 0f;
        return bb.weHaveBall ? 0f : Mathf.Clamp01(1f / (bb.distanceToBall + 0.1f));
    }
    public override void Execute() {
        var steer = GetComponent<SteeringAgent>();
        if (steer && ball!=null) steer.desiredMove = (ball.transform.position - transform.position).normalized;
    }
}
