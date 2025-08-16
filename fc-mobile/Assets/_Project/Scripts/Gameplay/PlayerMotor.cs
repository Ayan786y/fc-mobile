using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    public Transform body;
    public float baseSpeed = 6f;
    public float turnSpeed = 12f;
    public float sprintMultiplier = 1.3f;

    CharacterController _cc;
    Vector3 _vel;

    void Awake() { _cc = GetComponent<CharacterController>(); }

    public void Move(Vector2 moveInput, bool sprint)
    {
        Vector3 wish = new Vector3(moveInput.x, 0, moveInput.y);
        float speed = baseSpeed * (sprint ? sprintMultiplier : 1f);
        Vector3 desired = wish.normalized * speed;
        _vel = Vector3.Lerp(_vel, desired, Time.deltaTime * 10f);
        Vector3 motion = _vel;
        motion += Physics.gravity * Time.deltaTime;
        _cc.Move(motion * Time.deltaTime);

        if (wish.sqrMagnitude > 0.01f && body) {
            Vector3 look = new Vector3(_vel.x, 0, _vel.z);
            if (look.sqrMagnitude > 0.001f) body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(look), Time.deltaTime * turnSpeed);
        }
    }

    public void TeleportTo(Vector3 wp) {
        _cc.enabled = false; transform.position = wp; _cc.enabled = true;
        _vel = Vector3.zero;
    }
}
