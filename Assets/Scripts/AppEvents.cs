using System;
using UnityEngine;

public class AppEvents
{
        public static Action rightSwitchAction, leftSwitchAction;
        public static Action<float> rightBoostAction, leftBoostAction;
        public static Action rightBoostRelease, leftBoostRelease;
        public static Action<bool> moveCamera;

        public static void InvokeRightSwitchAction()
        {
                rightSwitchAction?.Invoke();
        }

        public static void InvokeLeftSwitchAction()
        {
                leftSwitchAction?.Invoke();
        }

        public static void InvokeRightBoostAction(float value)
        {
                rightBoostAction?.Invoke(value);
        }

        public static void InvokeLeftBoostAction(float value)
        {
                leftBoostAction?.Invoke(value);
        }

        public static void InvokeRightBoostRelease()
        {
                rightBoostRelease?.Invoke();
        }

        public static void InvokeLeftBoostRelease()
        {
                leftBoostRelease?.Invoke();
        }

        public static void InvokeMoveCamera(bool value)
        {
                var direction = value ? " left " : " right ";
                //Debug.Log("Moving camera to the " + direction);
                moveCamera?.Invoke(value);
        }
}