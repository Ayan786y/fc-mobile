using UnityEngine;
using System.Collections.Generic;

public class TeamManager : MonoBehaviour
{
    public string teamName = "Team";
    public List<PlayerMotor> players = new List<PlayerMotor>();
    public PlayerMotor goalkeeper;
    public Transform goalTarget;
}
