using System;

public class AppEvents
{
        public static Action switchAction;
        public static Action<float> boostAction;
        public static Action BoostRelease;

        public static void InvokeSwitchAction()
        {
                switchAction?.Invoke();
        }

        public static void InvokeBoostAction(float value)
        {
                boostAction?.Invoke(value);
        }

        public static void InvokeBoostRelease()
        {
                BoostRelease?.Invoke();
        }
}