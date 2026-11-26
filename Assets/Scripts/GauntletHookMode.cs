using System;
using UnityEngine;
using UnityEngine.XR.Hands.Gestures;

public class GauntletHookMode : GauntletMode
{
    [SerializeField] private float m_maxDistance;
    [SerializeField] private int layerMask = 64;
    
    public GameObject currentHookObject;
    private float mindistanceToHookObject;
    
    
    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable()
    {
        AppEvents.boostAction += boost;
        AppEvents.BoostRelease += boostRelease;
    }

    private void OnDisable()
    {
        AppEvents.boostAction -= boost;
        AppEvents.BoostRelease -= boostRelease;
    }

    public override void boostRelease()
    {
        if (currentHookObject != null)
        {
            Vector3 directionToTarget = (transform.position - currentHookObject.transform.position).normalized;
            player.transform.position = Vector3.MoveTowards(player.transform.position, currentHookObject.transform.position, Time.deltaTime * 100f);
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
        }
        else
        {
            Debug.DrawRay(transform.position, this.transform.forward * m_maxDistance, Color.red);
            currentHookObject = null;
        }
    }
    
    
}
