using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 1.6f, -3.5f);
    public float smoothSpeed = 10f;
    public Transform lookAtPoint;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smoothSpeed);
        if (lookAtPoint != null) transform.LookAt(lookAtPoint);
        else transform.LookAt(target.position + Vector3.up * 1.4f);
    }
}
