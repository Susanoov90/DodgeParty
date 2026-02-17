using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public TextMeshProUGUI timerText; // Référence au composant TMP
    private float elapsedTime = 0f; // Temps écoulé en secondes
    private bool isRunning = true; // Indique si le timer est en cours

    void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;

            // Convertir le temps écoulé en minutes et secondes
            int minutes = Mathf.FloorToInt(elapsedTime / 60);
            int seconds = Mathf.FloorToInt(elapsedTime % 60);

            // Mettre à jour le texte UI
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void ResetTimer()
    {
        elapsedTime = 0f;
        timerText.text = "00:00";
    }

    // Méthode pour récupérer le temps écoulé
    public float GetElapsedTime()
    {
        return elapsedTime; // Retourne le temps écoulé en secondes
    }
}
