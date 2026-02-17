using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f; // Vitesse de déplacement
    private Animator animator; // Référence à l'Animator
    private Rigidbody rb; // Référence au Rigidbody

    void Start()
    {
        animator = GetComponent<Animator>(); // Récupère l'Animator attaché au personnage
        rb = GetComponent<Rigidbody>(); // Récupère le Rigidbody
    }

    void Update()
    {
        // Obtenir les axes de déplacement
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Calculer le vecteur de mouvement
        Vector3 movement = new Vector3(horizontal, 0, vertical).normalized;

        // Activer le mouvement et l'animation seulement si une touche est pressée
        if (movement.magnitude > 0)
        {
            // Activer l'animation de course
            //animator.SetBool("isRunning", true);

            // Déplacement du personnage
            MoveCharacter(movement);
        }
        //else
        //{
            // Désactiver l'animation si aucune touche n'est pressée
            //animator.SetBool("isRunning", false);

        //}
    }

    void MoveCharacter(Vector3 movement)
    {
        // Appliquer le déplacement
        rb.MovePosition(transform.position + movement * speed * Time.deltaTime);

        // Tourner le personnage dans la direction du mouvement
        Quaternion toRotation = Quaternion.LookRotation(movement, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, Time.deltaTime * 10f);
    }
}
