using UnityEngine;
using UnityEngine.UI;  // To interact with UI elements

public class ButtonSoundEffect : MonoBehaviour
{
    public AudioSource audioSource; // Reference to the AudioSource
    public Button button; // Reference to the Button component

    void Start()
    {
        // Ensure button is assigned
        if(button != null)
        {
            // Add an onClick listener to the button
            button.onClick.AddListener(PlaySoundEffect);
        }
    }

    void PlaySoundEffect()
    {
        // Play the sound when the button is clicked
        if(audioSource != null)
        {
            audioSource.Play();
        }
    }
}
