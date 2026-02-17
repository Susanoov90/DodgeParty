using UnityEngine;

public class DestroyOnCollision : MonoBehaviour
{
    public float destroyDelay = 0.7f; // Temps avant destruction (en secondes)

    void OnCollisionEnter(Collision collision)
    {
        // Si l'objet touche le sol (Floor), il est détruit
        if (collision.gameObject.CompareTag("Floor"))
        {
            Destroy(gameObject, destroyDelay);
        }

        // Si l'objet touche les murs (Wall), il ne se passe rien
        if (collision.gameObject.CompareTag("Walls"))
        {
            Destroy(gameObject, destroyDelay);
        }
    }
}
