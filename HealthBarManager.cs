using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class HealthBarController : MonoBehaviour
{
    public Image healthFill;
    public Image healthBGFill;
    public TextMeshProUGUI remainingHealthText;
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isFlashing = false;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthBar();
        StartCoroutine(UpdateHealthBGFill());

        if (currentHealth / maxHealth <= 0.3f && !isFlashing)
        {
            StartCoroutine(FlashHealthBar());
        }
    }

    void UpdateHealthBar()
    {
        healthFill.fillAmount = currentHealth / maxHealth;
        remainingHealthText.text = Mathf.RoundToInt(currentHealth) + "/" + maxHealth;
    }

    IEnumerator UpdateHealthBGFill()
    {
        yield return new WaitForSeconds(0.5f);
        float elapsedTime = 0f;
        float duration = 0.8f;
        float startFill = healthBGFill.fillAmount;
        float targetFill = currentHealth / maxHealth;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            healthBGFill.fillAmount = Mathf.Lerp(startFill, targetFill, elapsedTime / duration);
            yield return null;
        }

        healthBGFill.fillAmount = targetFill;
    }

    IEnumerator FlashHealthBar()
    {
        isFlashing = true;
        while (currentHealth / maxHealth <= 0.3f)
        {
            healthFill.enabled = !healthFill.enabled;
            yield return new WaitForSeconds(0.3f);
        }
        healthFill.enabled = true;
        isFlashing = false;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }
}
