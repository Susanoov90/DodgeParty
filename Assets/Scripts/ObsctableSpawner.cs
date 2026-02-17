using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;      // Le prefab de l'obstacle
    public GameObject warningPrefab;       // Le prefab pour la zone d'avertissement
    public Transform spamingZone;          // Zone de spawn des obstacles
    public Transform ringArena;            // Parent où les obstacles et warnings doivent être instanciés
    public float spawnRate = 2f;           // Temps entre les spawns
    public float warningTime = 1f;         // Temps avant que l'obstacle tombe après l'avertissement
    public float groundHeight = 0f;        // Hauteur du sol
    public float warningOffsetY = 0.05f;   // Décalage en hauteur pour la zone d'avertissement

    private float nextSpawnTime;           // Suivi du temps pour le prochain spawn
    private int obstaclesPerWave = 1;      // Nombre initial d'obstacles par vague
    private float elapsedTime;             // Temps écoulé depuis le début du jeu

    void Update()
    {
        elapsedTime += Time.deltaTime;

        // Double le nombre d'obstacles toutes les 20 secondes
        if (Mathf.FloorToInt(elapsedTime / 20) > Mathf.FloorToInt((elapsedTime - Time.deltaTime) / 20))
        {
            obstaclesPerWave *= 2;
            Debug.Log($"Nouveau nombre d'obstacles par vague : {obstaclesPerWave}");
        }

        // Vérifie si c'est le moment de lancer une nouvelle vague
        if (Time.time >= nextSpawnTime)
        {
            SpawnWave();
            nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnWave()
    {
        for (int i = 0; i < obstaclesPerWave; i++)
        {
            // Calculer une position aléatoire pour chaque obstacle
            float randomX = UnityEngine.Random.Range(-spamingZone.localScale.x / 2, spamingZone.localScale.x / 2);
            float randomZ = UnityEngine.Random.Range(-spamingZone.localScale.z / 2, spamingZone.localScale.z / 2);

            Vector3 warningPosition = new Vector3(
                randomX + spamingZone.position.x,
                groundHeight + warningOffsetY,
                randomZ + spamingZone.position.z
            );

            // Instancier la zone d'avertissement dans RingArena
            GameObject warning = Instantiate(warningPrefab, warningPosition, Quaternion.identity, ringArena);
            Destroy(warning, warningTime); // Supprimer le warning après un temps défini

            // Lancer l'obstacle après un délai
            StartCoroutine(SpawnObstacleAfterWarning(randomX, randomZ));
        }
    }

    IEnumerator SpawnObstacleAfterWarning(float x, float z)
    {
        yield return new WaitForSeconds(warningTime);

        Vector3 obstacleSpawnPosition = new Vector3(
            x + spamingZone.position.x,
            spamingZone.position.y,
            z + spamingZone.position.z
        );

        // Instancier l'obstacle dans RingArena
        GameObject obstacle = Instantiate(obstaclePrefab, obstacleSpawnPosition, Quaternion.identity, ringArena);

        Rigidbody rb = obstacle.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
        }
    }
}
