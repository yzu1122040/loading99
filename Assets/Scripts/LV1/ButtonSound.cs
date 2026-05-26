using UnityEngine;

public class ButtonSound : MonoBehaviour
{
    public AudioSource audioSource;

    public void PlayButtonSound()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}