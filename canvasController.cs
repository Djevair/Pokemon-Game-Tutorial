using UnityEngine;
using System.Collections;

public class CanvasController : MonoBehaviour
{
    public GameObject nextTutorialCanvas;
    public float delay = 1f;

    public void ShowNextTutorialCanvasWithDelay()
    {
        StartCoroutine(ShowCanvasAfterDelay());
    }

    private IEnumerator ShowCanvasAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        nextTutorialCanvas.SetActive(true);
    }
}
