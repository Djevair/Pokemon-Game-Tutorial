using UnityEngine;

public class UISoundManager : MonoBehaviour
{
    public AudioSource uiClickSound;  // Reference to AudioSource

    public void PlayClickSound()
    {
        if (uiClickSound != null)
        {
            uiClickSound.Play();
        }
        else
        {
            Debug.LogWarning("UI Click Sound is not assigned!");
        }
    }
}
