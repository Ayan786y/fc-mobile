using UnityEngine;

public class SinglePlayerManager : MonoBehaviour
{
    public TeamManager humanTeam;
    [Range(0,10)] public int selectedPlayerIndex = 9;
    public InputReader inputReader;
    public Ball ball;
    public FollowCam followCam;

    void Start()
    {
        if (humanTeam == null || humanTeam.players.Count == 0) return;
        int idx = Mathf.Clamp(selectedPlayerIndex, 0, humanTeam.players.Count-1);
        var chosen = humanTeam.players[idx];
        var pc = chosen.GetComponent<PlayerController>();
        if (pc == null) pc = chosen.gameObject.AddComponent<PlayerController>();
        pc.input = inputReader;
        pc.ball = ball;
        foreach (var p in humanTeam.players) {
            if (p == chosen) continue;
            var otherPC = p.GetComponent<PlayerController>();
            if (otherPC != null) GameObject.DestroyImmediate(otherPC);
        }
        if (followCam != null) followCam.target = chosen.transform;
    }
}
