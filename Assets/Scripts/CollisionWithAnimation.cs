using UnityEngine;

public class DeathAnimationTrigger : MonoBehaviour
{
    public Animator animator; // Assurez-vous que l'Animator est assigné dans l'inspecteur

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle")) // Vérifiez si c'est un obstacle
        {
            // Déclencher l'animation de mort
            animator.SetTrigger("Death");

            // Désactiver les mouvements du personnage
            GetComponent<PlayerMovement>().enabled = false;

            // Supprimer l'obstacle après un délai
            Destroy(collision.gameObject, 0.5f);
        }
    }
}
