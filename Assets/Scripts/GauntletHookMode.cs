using UnityEngine;

public class GauntletHookMode : GauntletMode
{
    [SerializeField] private float m_maxDistance;
    [SerializeField] private int layerMask = 64;
    [SerializeField] private ChainSpawner chainSpawner;
    
    public GameObject currentHookObject;
    public float pullStrength;
    private float mindistanceToHookObject;  
    
    
    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable()
    {
        if (isLeft)
        {
            AppEvents.leftBoostAction += boost;
            AppEvents.leftBoostRelease += boostRelease;
        }
        else
        {
            AppEvents.rightBoostAction += boost;
            AppEvents.rightBoostRelease += boostRelease;
        }
        
    }

    private void OnDisable()
    {
        if (isLeft)
        {
            AppEvents.leftBoostAction -= boost;
            AppEvents.leftBoostRelease -= boostRelease;
        }
        else
        {
            AppEvents.rightBoostAction -= boost;
            AppEvents.rightBoostRelease -= boostRelease;
        }
    }

    public override void boostRelease()
    {
        if (currentHookObject != null)
        {
            Vector3 directionToTarget = (transform.position - currentHookObject.transform.position).normalized;
            body.AddForce(directionToTarget * -pullStrength, ForceMode.Impulse);
        }
    }

    protected override void boost(float value)
    {
        Ray ray = new Ray(this.transform.position, this.transform.forward * m_maxDistance);
        RaycastHit hitData;
        if (Physics.Raycast(ray, out hitData, m_maxDistance, layerMask, QueryTriggerInteraction.Collide))
        {
            //Debug.Log("Hit target: " + hitData.point);
            Debug.DrawRay(transform.position, this.transform.forward * hitData.distance, Color.yellow);
            currentHookObject = hitData.transform.gameObject;
            chainSpawner.setHookObject(currentHookObject);
        }
        else
        {
            Debug.DrawRay(transform.position, this.transform.forward * m_maxDistance, Color.red);
            currentHookObject = null;
        }
    }
    
    
}
