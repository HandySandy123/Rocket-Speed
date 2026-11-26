using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class Controller : MonoBehaviour
{
    PlayerActions actionAsset;
    [SerializeField] private InputActionReference RightSwitch, RightBoost;

    private void Start()
    {
        actionAsset = new PlayerActions();
        actionAsset.Enable();
        RightSwitch.action.Enable();
        RightBoost.action.Enable();
    }

    private void Update()
    {
        if (actionAsset.PlayerRightController.RightSwitch.triggered)
        {
            Debug.Log("RightSwitch triggered");
            AppEvents.InvokeSwitchAction();
        }

        var boostValue = actionAsset.PlayerRightController.RightBoost.ReadValue<float>();
        if (boostValue > 0.0f)
        {
            AppEvents.InvokeBoostAction(boostValue);
        }
        if(actionAsset.PlayerRightController.RightBoost.WasReleasedThisFrame()) AppEvents.InvokeBoostRelease();
    }
}
