using System;
using UnityEngine;

public class HolsterColorChanger : MonoBehaviour
{
    [SerializeField] private GauntletRocketMode rocket; 
    [SerializeField] private GauntletHookMode hook;

    [SerializeField]private Material hookMaterial, rocketMaterial;
    [SerializeField] private float value; 
    public MeshRenderer meshRenderer;
    public bool isLeft;
    
    enum gauntletMode
    {
        Rocket, 
        Hook
    }

    private void Start()
    {
        hookMaterial.enableInstancing = true;
        rocketMaterial.enableInstancing = true;
    }

    private gauntletMode mode = gauntletMode.Rocket;

    private void OnEnable()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        setMaterial(rocketMaterial);
        if (isLeft)
        {
            AppEvents.leftSwitchAction += switchMode;
            AppEvents.leftBoostAction += prepare;
            AppEvents.leftBoostRelease += switchMode;
        }
        else
        {
            AppEvents.rightSwitchAction += switchMode;
            AppEvents.rightBoostAction += prepare;
            AppEvents.rightBoostRelease += release;
        }
    }

    private void OnDisable()
    {
        if (isLeft)
        {
            AppEvents.leftSwitchAction -= switchMode;
            AppEvents.leftBoostAction -= prepare;
            AppEvents.leftBoostRelease -= switchMode;
        }
        else
        {
            AppEvents.rightSwitchAction -= switchMode;
            AppEvents.rightBoostAction -= prepare;
            AppEvents.rightBoostRelease -= release;
        }
    }

    private void prepare(float val)
    {
        var mat = meshRenderer.materials[1];
        value = val;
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

    private void setMaterial(Material mat)
    {
        var mats = meshRenderer.materials;
        mats[1] = mat;
        meshRenderer.materials = mats;
    }

    private void switchMode()
    {
        if (mode == gauntletMode.Rocket)
        {
            mode = gauntletMode.Hook;
            setMaterial(hookMaterial);
            
        } 
        else if(mode == gauntletMode.Hook)
        {
            mode = gauntletMode.Rocket;
            setMaterial(rocketMaterial);
        }
    }
}
