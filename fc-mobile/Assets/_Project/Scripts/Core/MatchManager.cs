using UnityEngine;
using System;

public class MatchManager : MonoBehaviour
{
    public static MatchManager Inst { get; private set; }
    public Ball ball;
    public TeamManager homeTeam;
    public TeamManager awayTeam;

    void Awake(){ Inst = this; }
    public void SetPossession(TeamManager t){ /* simple */ }
    public TeamManager InPossessionTeam => null;
    public void NotifyGoal(TeamManager scoringTeam){ Debug.Log("GOAL! " + scoringTeam.name); }
}
