using UnityEngine;
using UnityEngine.VFX;

public class LizardVFXEvents : MonoBehaviour
{
    [Header("Locomotion")]
    public VisualEffect stepVFX; //y mettre le VFX de step

    //Call l'animation event "Step"
    public void StepLizard()
    {
        Debug.Log("Step");
        stepVFX.Play();
    }

}
