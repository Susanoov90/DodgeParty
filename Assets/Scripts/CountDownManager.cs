using UnityEngine;
using UnityEngine.UI;
using TMPro; // Pour le texte TMP
using System.Collections;
using System.Collections.Specialized; // Nécessaire pour les IEnumerator

public class CountdownManager : MonoBehaviour
{
    public TextMeshProUGUI countdownText; // Référence au texte pour afficher le compte à rebours
    public GameObject timerUI; // Le GameObject contenant le timer
    public GameObject player; // Le joueur
    public GameObject npc; // Le NPC
    public GameObject obstacleSpawner; // L'objet qui génère les obstacles

    private float countdownTime = 6f; // Temps total pour le décompte (inclut GO!)
    private bool countdownActive = true;
    private int normalFontSize = 220; // Taille normale pour 3, 2, 1
    private int goFontSize = 105; // Taille réduite pour "GO!"

    void Start()
    {
        // Désactiver les personnages, le timer et les obstacles au début
        player.SetActive(false);
        npc.SetActive(false);
        timerUI.SetActive(false);
        obstacleSpawner.SetActive(false);

        // Lancer le compte à rebours
        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        RectTransform countdownTransform = countdownText.GetComponent<RectTransform>();

        while (countdownTime > 0)
        {
            countdownTime -= 1f;

            if (countdownTime > 1)
            {
                countdownText.text = Mathf.Ceil(countdownTime - 1).ToString(); // Affiche 3, 2, 1
                countdownText.fontSize = normalFontSize; // Taille normale
                countdownTransform.anchoredPosition = new Vector2(0,-100); // Centré pour les chiffres
            }
            else if (countdownTime > 0)
            {
                countdownText.text = "GO!"; // Affiche GO! à la fin
                countdownText.fontSize = goFontSize; // Taille réduite
                countdownTransform.anchoredPosition = new Vector2(5, -20); // Ajuste la position pour "GO!"
            }

            yield return new WaitForSeconds(1f); // Attendre 1 seconde
        }

        // Supprimer le texte du compte à rebours
        countdownText.text = "";

        // Activer les personnages, le timer et les obstacles
        player.SetActive(true);
        npc.SetActive(true);
        timerUI.SetActive(true);
        obstacleSpawner.SetActive(true);
    }

}
