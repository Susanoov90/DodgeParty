using UnityEngine;
using UnityEngine.AI;

public class NPCMovement : MonoBehaviour
{
    public float areaRadius = 10f;  // Rayon de la zone de déplacement
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        MoveToRandomPosition();
    }

    void MoveToRandomPosition()
    {
        // Générer une position aléatoire dans un cercle
        Vector3 randomDirection = Random.insideUnitSphere * areaRadius;
        randomDirection += transform.position;

        NavMeshHit hit;
        // Trouver la position la plus proche sur le NavMesh
        if (NavMesh.SamplePosition(randomDirection, out hit, areaRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void Update()
    {
        // Si l'agent est proche de sa destination, choisir une nouvelle position
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            MoveToRandomPosition();
        }
    }
}
