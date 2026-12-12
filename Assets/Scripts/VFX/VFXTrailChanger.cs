using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class VFXTrailChanger : MonoBehaviour
{
    [SerializeField] private BallBody ballBody;

    #region vfx
    [Header("VFXs Gameobjects Reference"), Space(15)]
    [Tooltip("VFXs trails gameobjects")]
    [SerializeField] private GameObject VFXImpact;
    [SerializeField] private GameObject VFXTrail1;
    [SerializeField] private GameObject VFXTrail2;
    [SerializeField] private GameObject VFXTrail3;
    [SerializeField] private GameObject VFXTrail4;
    [SerializeField] public Dictionary<int, GameObject> indexToTrail;
    #endregion
    private void OnEnable()
    {
        ballBody.OnImpactStarted.AddListener(SetTrailHit);
        ballBody.OnImpactEnded.AddListener(SetTrailToSpeed);
        ballBody.OnDecay.AddListener(ResetTrailHit);
    }

    private void OnDisable()
    {
        ballBody.OnImpactStarted.RemoveListener(SetTrailHit);
        ballBody.OnImpactEnded.RemoveListener(SetTrailToSpeed);
        ballBody.OnDecay.RemoveListener(ResetTrailHit);
    }

    private void Start()
    {
        ResetTrails();
    }

    public void SetTrailToSpeed()
    {
        int ballSpeedIndex = ballBody.currentSpeedIndex;

        ResetTrails();

        foreach(int i in indexToTrail.Keys)
        {
            if (ballSpeedIndex <= i)
            {
                indexToTrail[i].SetActive(true);
                break;
            }
        }
    }

    private void SetTrailHit()
    {
        ResetTrails();
        VFXImpact.SetActive(true);
    }

    private void ResetTrailHit()
    {
        VFXImpact.SetActive(false);
        SetTrailToSpeed();
    }

    public void ResetTrails()
    {
        VFXImpact.SetActive(false);
        VFXTrail1.SetActive(false);
        VFXTrail2.SetActive(false);
        VFXTrail3.SetActive(false);
        VFXTrail4.SetActive(false);
    }

    private void OnImpactStarted()
    {
        SetTrailToSpeed();
    }
}
