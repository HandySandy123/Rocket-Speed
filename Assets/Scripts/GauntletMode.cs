using System;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public partial class GauntletMode : MonoBehaviour
{
    protected XROrigin player;
    public XROrigin Player { get => player; set => player = value; }
    protected Rigidbody body;
    public Rigidbody Body { get => body; set => body = value; }
    public bool isLeft = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = player.GetComponent<Rigidbody>();
    }

    protected virtual void boost(float value)
    {
        
    }

    public virtual void boostRelease()
    {
        
    }
}
