using System;
using UnityEditor;
using UnityEngine;

public class ControllerRocketAnimator : MonoBehaviour
{
    Animator animator;
    [SerializeField] private bool isRocket, isLeft;
    

    private void OnEnable()
    {
        if (isLeft)
        {
            AppEvents.leftSwitchAction += switchMode;
        }
        else
        {
            AppEvents.rightSwitchAction += switchMode;
        }
        
    }

    private void OnDisable()
    {
        if (isLeft)
        {
            AppEvents.leftSwitchAction -= switchMode;
        }
        else
        {
            AppEvents.rightSwitchAction -= switchMode;
        }
    }

    private void Update()
    {
        isRocket = animator.GetBool("_isRocket");
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void switchMode()
    {
        Debug.Log("SwitchMode");
        animator.SetBool("_isRocket", !animator.GetBool("_isRocket"));
    }
}
