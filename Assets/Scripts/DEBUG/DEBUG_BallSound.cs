using System.Collections.Generic;
using UnityEngine;

public class DEBUG_BallSound : MonoBehaviour
{
    public AudioClip bounceSound;
    public List<AudioClip> hitSounds;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void PlayBounceSound()
    {
        SystemSound.Instance.PlayNewSound(SoundGroup.FXs, bounceSound);
    }

    public void PlayHitSound()
    {
        SystemSound.Instance.PlayNewSound(SoundGroup.FXs, hitSounds[Random.Range(0, hitSounds.Count)]);
    }
}
