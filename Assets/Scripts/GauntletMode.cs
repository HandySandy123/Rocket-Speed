using System;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public partial class GauntletMode : MonoBehaviour
{
    [SerializeField] protected XROrigin player;
    protected CharacterController characterController;
    [SerializeField] protected AimCorrector aimCorrector;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = player.GetComponent<CharacterController>();
    }

    private void Update()
    {
        aimCorrector.aimDirection = this.transform.forward;
    }

    protected virtual void boost(float value)
    {
        
    }

    public virtual void boostRelease()
    {
        
    }
}
