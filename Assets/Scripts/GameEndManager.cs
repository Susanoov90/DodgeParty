using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndManager : MonoBehaviour
{
    public GameObject player; // Référence au Player
    public GameObject npc; // Référence au NPC
    public GameTimer gameTimer; // Référence au script GameTimer

    private bool gameStarted = false; // Indique si le jeu a commencé
    private bool gameEnded = false; // Indique si la partie est terminée
    private bool playerDisappearedFirst = false; // Indique si le joueur a disparu en premier
    private bool npcDisappearedFirst = false; // Indique si le NPC a disparu en premier
    private bool playerGone = false; // Indique si le joueur a disparu
    private bool npcGone = false; // Indique si le NPC a disparu
    private float playerSurvivalTime = 0f; // Temps de survie du joueur
    private float npcSurvivalTime = 0f; // Temps de survie du NPC

    void Update()
    {
        if (gameEnded) return; // Si la partie est terminée, ne rien faire

        // Vérifiez si le jeu a officiellement commencé
        if (!gameStarted)
        {
            if (player != null && player.activeInHierarchy && npc != null && npc.activeInHierarchy)
            {
                gameStarted = true; // Le jeu commence après le compte à rebours
                Debug.Log("Le jeu a officiellement commencé. Surveillance des disparitions activée.");
            }
            return; // Sortir tant que le jeu n'a pas commencé
        }

        // Vérifiez si le joueur a disparu
        if (!playerGone && (player == null || !player.activeInHierarchy))
        {
            playerGone = true;
            playerSurvivalTime = gameTimer.GetElapsedTime(); // Enregistrer le temps de survie du joueur
            if (!npcGone) playerDisappearedFirst = true; // Le joueur a disparu en premier
            Debug.Log($"Le joueur a disparu. Temps de survie : {FormatTime(playerSurvivalTime)}. La partie continue.");
        }

        // Vérifiez si le NPC a disparu
        if (!npcGone && (npc == null || !npc.activeInHierarchy))
        {
            npcGone = true;
            npcSurvivalTime = gameTimer.GetElapsedTime(); // Enregistrer le temps de survie du NPC
            if (!playerGone) npcDisappearedFirst = true; // Le NPC a disparu en premier
            Debug.Log($"Le NPC a disparu. Temps de survie : {FormatTime(npcSurvivalTime)}. La partie continue.");
        }

        // Si les deux ont disparu, terminer la partie
        if (playerGone && npcGone)
        {
            EndGame();
        }
    }

    void EndGame()
    {
        gameEnded = true;
        string message = "";

        if (playerDisappearedFirst)
        {
            message = $"Vous avez perdu.\nVotre temps de survie : {FormatTime(playerSurvivalTime)}.\n" +
                      $"Temps de survie de l'adversaire : {FormatTime(npcSurvivalTime)}.";
        }
        else if (npcDisappearedFirst)
        {
            message = $"Vous avez gagné !\nVotre temps de survie : {FormatTime(playerSurvivalTime)}.\n" +
                      $"Temps de survie de l'adversaire : {FormatTime(npcSurvivalTime)}.";
        }

        Debug.Log("Fin de partie : " + message);

        // Stocker le message pour l'écran de fin
        GameEndData.EndMessage = message;

        // Charger la scène de fin
        SceneManager.LoadScene("GameOverMenu");
    }

    string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
