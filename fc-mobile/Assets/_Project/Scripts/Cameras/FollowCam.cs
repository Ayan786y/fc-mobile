using UnityEngine;

[ExecuteAlways]
public class FollowCam : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 2.4f, -5.2f);
    public float followSpeed = 10f;
    public float lookAhead = 1.2f;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followSpeed);
        Vector3 lookPoint = target.position + target.forward * lookAhead;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation((lookPoint - transform.position).normalized, Vector3.up), Time.deltaTime * followSpeed);
    }
}
