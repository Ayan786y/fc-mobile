using UnityEngine;

[RequireComponent(typeof(PlayerMotor))]
public class PlayerController : MonoBehaviour
{
    public InputReader input;
    public Ball ball;
    PlayerMotor _motor;

    void Awake() { _motor = GetComponent<PlayerMotor>(); }

    void Update() {
        Vector2 move = Vector2.zero;
        bool sprint = false;
        if (input != null) { move = input.Move; sprint = input.Sprint; }
        else { move = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")); sprint = Input.GetKey(KeyCode.LeftShift); }

        _motor.Move(move, sprint);

        if (ball != null) {
            if (ball.CanBeKickedBy(transform)) {
                if (input != null && input.Pass) { ball.Kick(transform.forward * 18f + Vector3.up * 1.2f, transform); input.Pass = false; }
                else if (input != null && input.Shoot) { ball.Kick(transform.forward * 26f + Vector3.up * 6f, transform); input.Shoot = false; }
                else { ball.DribbleWith(transform, 0.95f); }
            }
        }
    }
}
