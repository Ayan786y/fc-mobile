using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
    Rigidbody _rb;
    public Transform lastOwner;
    public LayerMask groundMask;
    public float groundDrag = 0.12f;
    public float airDrag = 0.02f;
    public float maxSpeed = 40f;

    void Awake() {
        _rb = GetComponent<Rigidbody>();
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
        _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        _rb.drag = airDrag;
    }

    void FixedUpdate() {
        if (_rb.velocity.magnitude > maxSpeed) _rb.velocity = _rb.velocity.normalized * maxSpeed;
    }

    public void Kick(Vector3 velocity, Transform owner=null) {
        lastOwner = owner;
        _rb.velocity = velocity;
    }

    public bool CanBeKickedBy(Transform t) {
        return Vector3.Distance(transform.position, t.position) < 1.8f;
    }

    public void DribbleWith(Transform t, float tightness=0.9f) {
        Vector3 target = t.position + t.forward * 1.05f + Vector3.up * 0.12f;
        Vector3 to = (target - transform.position);
        _rb.AddForce(to * (12f * tightness), ForceMode.Acceleration);
        Vector3 horiz = new Vector3(t.forward.x,0,t.forward.z).normalized * Mathf.Min(6f, _rb.velocity.magnitude + 6f*Time.fixedDeltaTime);
        _rb.velocity = Vector3.Lerp(_rb.velocity, new Vector3(horiz.x, _rb.velocity.y, horiz.z), 0.08f);
        lastOwner = t;
        var mm = MatchManager.Inst; if (mm != null) {
            var tm = t.GetComponentInParent<TeamManager>();
            if (tm) mm.SetPossession(tm);
        }
    }

    public void ResetToCenter() {
        _rb.velocity = Vector3.zero; _rb.angularVelocity = Vector3.zero; transform.position = Vector3.up * 0.22f;
    }
}
