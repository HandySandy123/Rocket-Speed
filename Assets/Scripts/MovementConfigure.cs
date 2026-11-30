using System;
using Unity.XR.CoreUtils;
using UnityEngine;

public class MovementConfigure : MonoBehaviour
{
    public Rigidbody rigidbody;
    public CapsuleCollider capsuleCollider;
    public XROrigin origin;
    public float rotationAngle = 12.5f;


    private void OnEnable()
    {
        AppEvents.moveCamera += rotate;
        origin = gameObject.GetComponent<XROrigin>();
        rigidbody = gameObject.GetComponent<Rigidbody>();
    }

    private void OnDisable()
    {
        AppEvents.moveCamera -= rotate;
    }

    public void rotate(bool left)
    {
        var direction = left ? rotationAngle : -rotationAngle;
        origin.transform.Rotate(Vector3.up, direction);
    }
}
