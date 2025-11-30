using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PokeballThrower : MonoBehaviour
{
    public GameObject pokeballPrefab;          // Pokéball prefab (set in inspector)
    public Transform throwStartPos;           // Position where Pokéball starts (e.g., near the player)
    public Transform targetPokemon;           // Pokémon to be captured (assign the Pokémon's transform)
    public GameObject successCanvas;          // UI Canvas that shows success message when Pokémon is captured

    private GameObject currentPokeball;       // Instance of the Pokéball

    // Called when the button is clicked
    public void ThrowPokeball()
    {
        Debug.Log("✅ ThrowPokeball() called!");
        
        if (pokeballPrefab == null)
        {
            Debug.LogError("❌ ERROR: Pokéball Prefab is NOT assigned in the Inspector!");
            return;
        }
        if (throwStartPos == null)
        {
            Debug.LogError("❌ ERROR: throwStartPos is NOT assigned in the Inspector!");
            return;
        }
        if (targetPokemon == null)
        {
            Debug.LogError("❌ ERROR: targetPokemon is NOT assigned in the Inspector!");
            return;
        }

        StartCoroutine(CaptureSequence());
    }

    private IEnumerator CaptureSequence()
    {
        // Instantiate the Pokéball at the starting position
        currentPokeball = Instantiate(pokeballPrefab, throwStartPos.position, Quaternion.identity);

        if (currentPokeball == null)
        {
            Debug.LogError("❌ ERROR: Pokéball failed to instantiate!");
            yield break;
        }

        Debug.Log("✅ Pokéball Instantiated at " + throwStartPos.position);

        // Ensure the Pokéball is visible
        currentPokeball.SetActive(true);
        currentPokeball.transform.localScale = Vector3.one * 2f; // Increase size for visibility

        // Move the Pokéball towards the Pokémon
        float duration = 0.5f;
        float elapsedTime = 0f;

        Debug.Log("🎯 Moving Pokéball towards " + targetPokemon.position);

        while (elapsedTime < duration)
        {
            if (currentPokeball == null)
            {
                Debug.LogError("❌ ERROR: Pokéball was destroyed before reaching the target!");
                yield break;
            }

            currentPokeball.transform.position = Vector3.Lerp(throwStartPos.position, targetPokemon.position, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        Debug.Log("🎯 Pokéball reached the target!");

        // Hide the Pokémon when the Pokéball reaches it
        targetPokemon.gameObject.SetActive(false);
        Debug.Log("✅ Pokémon captured, hiding it!");

        // Shake the Pokéball three times
        for (int i = 0; i < 3; i++)
        {
            Vector3 originalPos = currentPokeball.transform.position;
            currentPokeball.transform.position += new Vector3(0.2f, 0, 0); // Move to the right
            yield return new WaitForSeconds(0.2f);
            currentPokeball.transform.position = originalPos; // Return to the original position
            yield return new WaitForSeconds(0.2f); // Wait before shaking again
        }

        Debug.Log("✅ Pokéball shake sequence complete!");

        // Show the success canvas after the Pokéball finishes shaking
        successCanvas.SetActive(true);
        Debug.Log("🏆 Success canvas activated!");

        // Make sure the Pokéball stays in place
        currentPokeball.transform.position = targetPokemon.position;
        currentPokeball.transform.rotation = Quaternion.identity; // Reset rotation to avoid weird angles

        Debug.Log("🎉 Pokéball remains in the scene after capture!");
    }
}
