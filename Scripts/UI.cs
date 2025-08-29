using UnityEngine;

public class UI : MonoBehaviour
{
    private bool isPaused = false;
    
    // VOTRE MÉTHODE EXISTANTE (gardez-la)
    public void TogglePause()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            isPaused = false;
            Debug.Log("Jeu repris");
        }
        else
        {
            Time.timeScale = 0f;
            isPaused = true;
            Debug.Log("Jeu en pause");
        }
    }
    
    public void PauseGame()
    {
        Time.timeScale = 0f;
        isPaused = true;
        Debug.Log("Jeu en pause");
    }
    
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        Debug.Log("Jeu repris");
    }
}