using UnityEngine;

public class AimCorrector : MonoBehaviour
{

    public Vector3 aimDirection;

    [SerializeField] private float distance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 offset = new Vector3(0,distance,0);
        transform.localPosition = aimDirection + offset;
        //Debug.Log(aimDirection + offset);
    }
}
