using UnityEngine;

public class DeathAnimationController : MonoBehaviour
{
    public Animator deathAnimator; // Animator lié à AnimationDeath
    public float delayBeforeDisappear = 2f; // Temps avant disparition du personnage
    private bool isDead = false; // Empêcher plusieurs déclenchements

    void Start()
    {
        // Vérifier que l'Animator est assigné
        if (deathAnimator == null)
        {
            Debug.LogError("Animator non assigné dans DeathAnimationController ! Assignez-le dans l'inspecteur.");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") && !isDead)
        {
            isDead = true; // Marquer le personnage comme "mort"
            Debug.Log("Collision avec l'obstacle détectée ! Déclenchement de l'animation Death.");

            // Désactiver le Run Animator (s'il existe)
            Animator runAnimator = GetComponent<Animator>();
            if (runAnimator != null)
            {
                runAnimator.enabled = false;
                Debug.Log("Run Animator désactivé.");
            }

            // Activer l'animation Death
            if (deathAnimator != null)
            {
                deathAnimator.SetTrigger("Death");
                Debug.Log("Trigger Death envoyé à l'Animator DeathController.");
            }
            else
            {
                Debug.LogError("DeathAnimator non assigné !");
            }

            // Détruire l'obstacle
            Destroy(collision.gameObject);
            Debug.Log($"Obstacle {collision.gameObject.name} détruit.");

            // Déclencher la disparition après un délai
            Invoke(nameof(Disappear), delayBeforeDisappear);
        }
    }

    void Update()
    {
        // Vérifier si l'animation FallingBackDeath est en cours
        if (deathAnimator != null && deathAnimator.GetCurrentAnimatorStateInfo(0).IsName("FallingBackDeath"))
        {
            Debug.Log("Animation FallingBackDeath en cours.");
        }
    }

    void Disappear()
    {
        Debug.Log("Le personnage disparaît.");
        gameObject.SetActive(false); // Désactive le personnage
        // Pour supprimer complètement, utilisez : Destroy(gameObject);
    }
}
