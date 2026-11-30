using System;
using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class GauntletRocketMode : GauntletMode
{
    [SerializeField]
    private float chargeVal = 0, chargeStrength = 2f, maxBoost = 100f, boosterTime = 3, boostIncrease = 2f;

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

    void OnDisable()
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
        Debug.Log("boostRelease with " + this.transform.forward * chargeVal);
        body.AddForce(this.transform.forward * (chargeVal * boostIncrease), ForceMode.Impulse);
        chargeVal = 0f;
    }
    
    /*
     * Boost takes in value, which is the normalized value of the pressure exhibited on the trigger button. The harder you press, the faster the charge fills
     */
    protected override void boost(float value)
    {
        chargeVal = Mathf.Lerp(chargeVal, 1, value * Time.deltaTime * chargeStrength);
        //chargeVal = Map(chargeVal, 0f, 0.6f, 0f, 1f);
        if(chargeVal is > 0 and < 1.0f)
        {
            //Debug.Log("Booster is charged by: " + chargeVal);
        } else if (Mathf.Approximately(chargeVal, 1))
        {
            //Debug.Log("Booster is fully charged");
        }
        
    }

    public float Map(float value, float from1, float to1, float from2, float to2)
    {
        return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
    }
}
