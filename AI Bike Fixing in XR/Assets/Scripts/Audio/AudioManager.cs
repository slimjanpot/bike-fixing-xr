using UnityEngine;

[System.Serializable]
public class AudioKeyMapping
{
    public string actionName;       // Name of the action (for clarity)
    public KeyCode key;             // The keyboard key to trigger this action
    public AudioClip audioClip;     // The audio clip to play
}

public class AudioManager : MonoBehaviour
{
    public AudioKeyMapping[] audioMappings; // Array of key-to-audio mappings
    private AudioSource audioSource;

    void Start()
    {
        // Set up the audio source
        audioSource = GetComponent<AudioSource>();
        if (!audioSource)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        // Check all key mappings
        foreach (var mapping in audioMappings)
        {
            if (Input.GetKeyDown(mapping.key))
            {
                PlayAudio(mapping.audioClip);
            }
        }
    }

    void PlayAudio(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
        else
        {
            audioSource.Stop(); // Stop the currently playing audio
        }
    }
}