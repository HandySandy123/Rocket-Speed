using System;
using UnityEditor;
using UnityEngine;

public class ControllerRocketAnimator : MonoBehaviour
{
    Animator animator;
    [SerializeField] private bool isRocket;
    

    private void OnEnable()
    {
        AppEvents.switchAction += switchMode;
    }

    private void OnDisable()
    {
        AppEvents.switchAction -= switchMode;
    }

    private void Update()
    {
        isRocket = animator.GetBool("isRocket");
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void switchMode()
    {
        Debug.Log("SwitchMode");
        animator.SetBool("isRocket", !animator.GetBool("isRocket"));
    }
}
