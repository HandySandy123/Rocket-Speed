using System;
using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class GauntletRocketMode : GauntletMode
{
    [SerializeField] private float chargeVal = 0, chargeStrength = 2f, maxBoost = 100f, boosterTime = 3;

    void OnEnable()
    {
        AppEvents.boostAction += boost;
        AppEvents.BoostRelease += boostRelease;
    }

    void OnDisable()
    {
        AppEvents.boostAction -= boost;
        AppEvents.BoostRelease -= boostRelease;

    }

    private void Update()
    {
        
    }

    public override void boostRelease()
    {
        var boostTime = boosterTime * boosterTime;
        var time = Time.time;
        StartCoroutine(shootForward(boostTime, time));
        

    }

    private IEnumerator shootForward(float boostTime, float time)
    {
        var timeTillStop = time + boostTime;
        var boosterWeight = 10f;
        var currentChargeVal = chargeVal;
        var boostTimeMod = boostTime * currentChargeVal;
        //Debug.Log("Player will blast for " + boostTime + " seconds");
        var velocity = this.transform.forward * (boosterWeight * (chargeVal * maxBoost * (Time.deltaTime * boostTimeMod)));

        while (timeTillStop > Time.time)
        {
            //Debug.Log("Current Time: " + Time.time);
            //Debug.Log("Expected Stoptime: " + timeTillStop);
            //Debug.Log("Moving at a period of " + chargeVal);
            player.transform.position = Vector3.Lerp(player.transform.position, player.transform.position + velocity, currentChargeVal * Time.deltaTime);
            yield return null;
        }
        //Debug.Log("Player stopped blasting");
        chargeVal = 0f;
    }
    

    
    /*
     * Boost takes in value, which is the normalized value of the pressure exhibited on the trigger button. The harder you press, the faster the charge fills
     */
    protected override void boost(float value)
    {
        StopAllCoroutines();
        chargeVal = Mathf.Lerp(chargeVal, 1, value * Time.deltaTime * chargeStrength);
        chargeVal = Mathf.Clamp(chargeVal, 0, 1);
        if(chargeVal is > 0 and < 1.0f)
        {
            //Debug.Log("Booster is charged by: " + chargeVal);
        } else if (Mathf.Approximately(chargeVal, 1))
        {
            //Debug.Log("Booster is fully charged");
        }
        
    }
}
