using UnityEngine;
using System.Collections;
using UnityEngine.UI; // Required for UI elements

public class EvolutionManager : MonoBehaviour
{
    public GameObject bulbasaur;  
    public GameObject ivysaur;    
    public float flashDuration = 2f; 
    public float flashInterval = 0.2f; 
    public AnimationCurve morphCurve; 

    public AudioClip evolutionSound;  // Evolution sound effect
    private AudioSource audioSource;  // Audio source component

    public GameObject evolutionCompleteCanvas; // UI Canvas for evolution complete message

    private bool isEvolving = false; 

    void Start()
    {
        audioSource = GetComponent<AudioSource>();  
        evolutionCompleteCanvas.SetActive(false); // Hide canvas at start
    }

    public void Evolve()
    {
        if (!isEvolving)
        {
            audioSource.PlayOneShot(evolutionSound);  
            StartCoroutine(EvolutionEffect());       
        }
    }

    private IEnumerator EvolutionEffect()
    {
        isEvolving = true;
        float elapsedTime = 0f;
        bool isVisible = true; 

        Vector3 originalScale = bulbasaur.transform.localScale;
        Vector3 targetScale = originalScale * 1.2f; 

        while (elapsedTime < flashDuration)
        {
            isVisible = !isVisible;
            bulbasaur.SetActive(isVisible);

            float scaleLerp = morphCurve != null ? morphCurve.Evaluate(elapsedTime / flashDuration) : (elapsedTime / flashDuration);
            bulbasaur.transform.localScale = Vector3.Lerp(originalScale, targetScale, scaleLerp);

            elapsedTime += flashInterval;
            yield return new WaitForSeconds(flashInterval);
        }

        bulbasaur.SetActive(false);
        bulbasaur.transform.localScale = originalScale;

        ivysaur.SetActive(true);
        ivysaur.transform.localScale = Vector3.zero; 

        float morphTime = 0.5f; 

        for (float t = 0; t < morphTime; t += Time.deltaTime)
        {
            float scaleFactor = t / morphTime;
            ivysaur.transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, scaleFactor);
            yield return null;
        }

        ivysaur.transform.localScale = originalScale;

        // Show Evolution Complete Canvas
        evolutionCompleteCanvas.SetActive(true);

        isEvolving = false;
    }
}
