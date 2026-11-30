using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class Controller : MonoBehaviour
{
    PlayerActions actionAsset;
    [SerializeField] private InputActionReference RightSwitch, RightBoost, LeftSwitch, LeftBoost, moveCamera;

    [SerializeField, Range(0, 1)]private float cameraMovementThreshold = 0.25f;

    private void Start()
    {
        actionAsset = new PlayerActions();
        actionAsset.Enable();
        RightSwitch.action.Enable();
        RightBoost.action.Enable();
        LeftSwitch.action.Enable();
        LeftBoost.action.Enable();
        moveCamera.action.Enable();
    }

    private void Update()
    {
        //Debug.Log(actionAsset.Camera.moveCam.ReadValue<Vector2>().x);
        var cameraMovement = actionAsset.Camera.moveCam.ReadValue<Vector2>().x;
        if (cameraMovement > cameraMovementThreshold && cameraMovement > 0)
        {
            AppEvents.InvokeMoveCamera(true);
        }

        if (cameraMovement < -cameraMovementThreshold && cameraMovement < 0)
        {
            AppEvents.InvokeMoveCamera(false);
        }
        
        
        if (actionAsset.PlayerRightController.RightSwitch.triggered)
        {
            Debug.Log("RightSwitch triggered");
            AppEvents.InvokeRightSwitchAction();
        }

        if (actionAsset.PlayerLeftController.LeftSwitch.triggered)
        {
            Debug.Log("LeftSwitch triggered");
            AppEvents.InvokeLeftSwitchAction();
        }

        var rightBoostValue = actionAsset.PlayerRightController.RightBoost.ReadValue<float>();
        if (rightBoostValue > 0.0f)
        {
            AppEvents.InvokeRightBoostAction(rightBoostValue);
        }
        if(actionAsset.PlayerRightController.RightBoost.WasReleasedThisFrame()) AppEvents.InvokeRightBoostRelease();
        var leftBoostValue = actionAsset.PlayerLeftController.LeftBoost.ReadValue<float>();
        if (leftBoostValue > 0.0f)
        {
            AppEvents.InvokeLeftBoostAction(leftBoostValue);
        }
        if(actionAsset.PlayerLeftController.LeftBoost.WasReleasedThisFrame()) AppEvents.InvokeLeftBoostRelease();
    }
}
