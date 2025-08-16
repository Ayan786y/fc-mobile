using UnityEngine;

public class Blackboard : MonoBehaviour
{
    public TeamManager team;
    public Ball ball;
    public float distanceToBall;
    public bool weHaveBall;

    void Awake() {
        if (ball == null) ball = FindObjectOfType<Ball>();
        if (team == null) team = GetComponentInParent<TeamManager>();
    }

    void Update() {
        if (ball == null) return;
        distanceToBall = Vector3.Distance(transform.position, ball.transform.position);
        weHaveBall = MatchManager.Inst && MatchManager.Inst.InPossessionTeam == team;
    }
}
