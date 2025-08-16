using UnityEngine;

[RequireComponent(typeof(PlayerMotor))]
public class SteeringAgent : MonoBehaviour
{
    PlayerMotor _motor;
    public Vector3 desiredMove;

    void Awake(){ _motor = GetComponent<PlayerMotor>(); }
    void Update(){
        Vector2 inp = new Vector2(desiredMove.x, desiredMove.z);
        _motor.Move(inp, false);
    }
}
