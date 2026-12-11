using UnityEngine;
using UnityEngine.Events;
using UnityEngine.VFX;

public class LizardVFXEvents : MonoBehaviour
{
    [Header("Universal")]
    public VisualEffect stepVFX; //y mettre le VFX de step
    [Tooltip("Rebroadcast of the animation step key")]
    public UnityEvent OnStep;

    //Call l'animation event "Step"
    public void StepLizard()
    {
        Debug.Log("Step");
        stepVFX.Play();
        //À chaque event, le VFX apparait
        OnStep?.Invoke();
    }

}
