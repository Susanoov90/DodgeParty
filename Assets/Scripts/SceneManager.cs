using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{
    // Fonction pour changer de scène
    public void LoadGameScene(int sceneName)
    {
        // Remplacez "DodgePartyScene" par le nom exact de votre scène de jeu
        Debug.Log("Chargement de DodgePartyScene...");
        SceneManager.LoadScene(sceneName);
    }
}
