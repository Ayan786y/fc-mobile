using UnityEngine;

[RequireComponent(typeof(PlayerMotor))]
public class AIController : MonoBehaviour
{
    void Start()
    {
        if (!GetComponent<Blackboard>()) gameObject.AddComponent<Blackboard>();
        if (!GetComponent<SteeringAgent>()) gameObject.AddComponent<SteeringAgent>();
        if (!GetComponent<UA_RunToBall>()) gameObject.AddComponent<UA_RunToBall>();
    }
}
