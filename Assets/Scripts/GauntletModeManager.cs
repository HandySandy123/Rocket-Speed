using System;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class GauntletModeManager : MonoBehaviour
{
    private bool isRocket = true;
    GauntletRocketMode rocketMode;
    GauntletHookMode hookMode;
    private GauntletMode activeMode;
    [SerializeField] TrackedPoseDriver trackedPoseDriver;
    [SerializeField] XROrigin player;
    [SerializeField] Rigidbody body;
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
        rocketMode.Player = player;
        rocketMode.Body = body;
        hookMode = GetComponent<GauntletHookMode>();
        hookMode.Player = player;
        hookMode.Body = body;
        activeMode = rocketMode;
        hookMode.enabled = false;
    }

    private void Update()
    {
        aimDirection = trackedPoseDriver.positionAction.ReadValue<Vector3>();
    }

    private void setGauntletMode()
    {
        isRocket = !isRocket;
        if (isRocket)
        {
            activeMode = rocketMode;
            rocketMode.enabled = true;
            hookMode.enabled = false;
        }
        else
        {
            activeMode = hookMode;
            rocketMode.enabled = false;
            hookMode.enabled = true;
        }
    }
}
