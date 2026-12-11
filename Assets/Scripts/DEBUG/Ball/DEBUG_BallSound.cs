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
        SystemSound.instance.PlayNewSound(SoundGroup.FXs, bounceSound);
    }

    public void PlayHitSound()
    {
        SystemSound.instance.PlayNewSound(SoundGroup.FXs, hitSounds[Random.Range(0, hitSounds.Count)]);
    }
}
