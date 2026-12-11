using UnityEngine;

public class DEBUG_PlayerSound : MonoBehaviour
{
    public AudioClip hitSound;
    public AudioClip deathSound;

    public void PlayHitSound()
    {
        SystemSound.instance.PlayNewSound(SoundGroup.Voices, hitSound);
    }
    
    public void PlayDeathSound()
    {
        SystemSound.instance.PlayNewSound(SoundGroup.Voices, deathSound);
    }
}
