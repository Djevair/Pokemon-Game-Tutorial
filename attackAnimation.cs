using UnityEngine;

public class PokemonAttack : MonoBehaviour
{
    public Animator pokemonAnimator; // Assign this in the Inspector

    public void PerformTackle()
    {
        pokemonAnimator.SetTrigger("Tackle");
    }
}
