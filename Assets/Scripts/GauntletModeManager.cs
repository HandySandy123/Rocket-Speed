using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class GauntletModeManager : MonoBehaviour
{
    private bool isRocket = true;
    GauntletRocketMode rocketMode;
    GauntletHookMode hookMode;
    public Vector3 aimDirection;

    private void OnEnable()
    {
        AppEvents.rightSwitchAction += setGauntletMode;
    }

    private void OnDisable()
    {
        AppEvents.rightSwitchAction -= setGauntletMode;
    }

    private void Start()
    {
        rocketMode = GetComponent<GauntletRocketMode>();
        hookMode = GetComponent<GauntletHookMode>();
        hookMode.enabled = false;
    }

    private void setGauntletMode()
    {
        isRocket = !isRocket;
        if (isRocket)
        {
            rocketMode.enabled = true;
            hookMode.enabled = false;
        }
        else
        {
            rocketMode.enabled = false;
            hookMode.enabled = true;
        }
    }
}
