using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndMenuScript : MonoBehaviour
{
    public TextMeshProUGUI endMessageText; // Référence au texte pour afficher le message

    void Start()
    {
        // Afficher le message de fin
        endMessageText.text = GameEndData.EndMessage;
    }

    public void RestartGame()
    {
        // Revenir à la scène principale
        SceneManager.LoadScene(0);
    }
}
