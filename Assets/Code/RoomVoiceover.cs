using UnityEngine;

public class RoomVoiceover : MonoBehaviour
{
    public AudioClip voiceoverClip;
    public float delayBeforePlay = 1.5f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = voiceoverClip;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 1f;
        Invoke(nameof(PlayVoiceover), delayBeforePlay);
    }

    void PlayVoiceover()
    {
        audioSource.Play();
    }
}