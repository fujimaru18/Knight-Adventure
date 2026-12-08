using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private AudioSource musicAudioSource;

    private void Awake()
    {
        musicAudioSource = GetComponent<AudioSource>();
    }
    
}
