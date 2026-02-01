using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Laad een scene op naam
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Sluit de game (werkt alleen in build)
    public void QuitGame()
    {
        Application.Quit();
    }

    // Herlaad huidige scene
    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Laad volgende scene in Build Settings
    public void LoadNextScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex + 1);
    }

    // Laad scene via index
    public void LoadSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }
}
