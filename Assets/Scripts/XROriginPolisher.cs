using UnityEngine;

public class XROriginPolisher : MonoBehaviour
{
    CharacterController characterController;
    [SerializeField]float gravityModifier;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!characterController.isGrounded)
        {
            characterController.Move(Vector3.up * (gravityModifier * Time.deltaTime));
        }
    }
}
