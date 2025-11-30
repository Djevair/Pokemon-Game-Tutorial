using UnityEngine;
using System.Collections;

public class BattleSystem : MonoBehaviour
{
    public HealthBarController playerHealthBar;  // Player's HP bar
    public HealthBarController enemyHealthBar;   // Enemy's HP bar
    private bool playerTurn = true;

    public GameObject captureCanvas;  // Reference to the canvas with the capture message
    public GameObject battleUICanvas; // Reference to the battle UI canvas

    void Start()
    {
        // Make sure the capture canvas is hidden initially
        captureCanvas.SetActive(false);
        battleUICanvas.SetActive(true);  // Ensure the battle UI is visible at the start
    }

    public void UseMove(string moveName)
    {
        if (!playerTurn) return; // Prevent multiple inputs while waiting for the turn

        float damage = GetMoveDamage(moveName);
        StartCoroutine(ExecuteTurn(damage));
    }

    float GetMoveDamage(string moveName)
    {
        switch (moveName)
        {
            case "Tackle": return 10f;
            case "VineWhip": return 15f;
            case "Growl": return 0f; // No damage, could apply a debuff later
            case "RazorLeaf": return 25f;
            default: return 0f;
        }
    }

    IEnumerator ExecuteTurn(float playerDamage)
    {
        playerTurn = false;

        // Player's attack
        enemyHealthBar.TakeDamage(playerDamage);
        yield return new WaitForSeconds(1.5f); // Wait before enemy's turn

        // Check if enemy fainted
        if (enemyHealthBar.GetCurrentHealth() <= 0)
        {
            Debug.Log("Enemy Fainted! Player Wins!");
            yield break;
        }

        // Check if the enemy's health is below 30% and show capture canvas
        if (enemyHealthBar.GetCurrentHealth() / enemyHealthBar.maxHealth <= 0.3f)
        {
            // Hide the battle UI canvas
            battleUICanvas.SetActive(false);

            // Show the capture canvas
            captureCanvas.SetActive(true);
        }

        // Enemy's turn
        float enemyDamage = GetRandomEnemyAttack();
        Debug.Log("Enemy Attacks!");
        playerHealthBar.TakeDamage(enemyDamage);
        yield return new WaitForSeconds(1.5f);

        // Check if player fainted
        if (playerHealthBar.GetCurrentHealth() <= 0)
        {
            Debug.Log("Player Fainted! Enemy Wins!");
            yield break;
        }

        playerTurn = true; // Player can choose another move
    }

    float GetRandomEnemyAttack()
    {
        string[] enemyMoves = { "Scratch", "Bite", "TailWhip" };
        string chosenMove = enemyMoves[Random.Range(0, enemyMoves.Length)];

        switch (chosenMove)
        {
            case "Scratch": return 12f;
            case "Bite": return 18f;
            case "TailWhip": return 0f; // No damage, could add a defense debuff later
            default: return 0f;
        }
    }
}
