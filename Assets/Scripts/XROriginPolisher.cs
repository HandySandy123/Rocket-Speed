using UnityEngine;

public class XROriginPolisher : MonoBehaviour
{
    private Rigidbody rigidbody;
    [SerializeField]float gravityModifier;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        rigidbody.mass = gravityModifier;
    }
}
