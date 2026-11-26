using System;
using UnityEngine;

public class HolsterColorChanger : MonoBehaviour
{
    [SerializeField] private GauntletRocketMode rocket; 
    [SerializeField] private GauntletHookMode hook;

    private Material hookMaterial, rocketMaterial;
    private MeshRenderer meshRenderer;
    
    enum gauntletMode
    {
        Rocket, 
        Hook
    }

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.materials[1] = rocketMaterial;
    }

    private gauntletMode mode = gauntletMode.Rocket;

    private void OnEnable()
    {
        AppEvents.switchAction += switchMode;
        AppEvents.boostAction += prepare;
        AppEvents.BoostRelease += release;
    }

    private void OnDisable()
    {
        AppEvents.switchAction -= switchMode;
        AppEvents.boostAction -= prepare;
        AppEvents.BoostRelease -= release;
    }

    private void prepare(float val)
    {
        var mat = meshRenderer.materials[1];
        switch (mode)
        {
            case gauntletMode.Rocket:
                
                mat.SetFloat("_rocket_value", val);
                break;
            case gauntletMode.Hook:
                if (hook.currentHookObject != null)
                {
                    mat.SetInt("_Valid_Target", 1);
                }
                else
                {
                    mat.SetInt("_Valid_Target", 0);
                }

                break;
                
        }
    }

    private void release()
    {
        var mat = meshRenderer.materials[1];
        switch (mode)
        {
            case gauntletMode.Rocket:
                mat.SetFloat("_rocket_value", 0);
                break;
            case gauntletMode.Hook:
                mat.SetInt("_Valid_Target", 0);
                break;
        }
    }

    private void switchMode()
    {
        if (mode == gauntletMode.Rocket)
        {
            mode = gauntletMode.Hook;
            meshRenderer.materials[1] = hookMaterial;
            
        } 
        else if(mode == gauntletMode.Hook)
        {
            mode = gauntletMode.Rocket;
            meshRenderer.materials[1] = rocketMaterial;
        }
    }
}
