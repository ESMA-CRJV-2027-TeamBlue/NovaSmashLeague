using UnityEngine;

public class DEBUG_PlayerSound : MonoBehaviour
{
    public AudioClip hitSound;
    public AudioClip deathSound;

    public void PlayHitSound()
    {
        SystemSound.Instance.PlayNewSound(SoundGroup.Voices, hitSound);
    }
    
    public void PlayDeathSound()
    {
        SystemSound.Instance.PlayNewSound(SoundGroup.Voices, deathSound);
    }
}
