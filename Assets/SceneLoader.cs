using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadGameScene()
    {
        SceneManager.LoadScene("fa");
    }

    public void LoadCreditsScene()
    {
        SceneManager.LoadScene("Credits");
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Replace with your actual main menu scene name
    }

    public void LoadHowToPlay()
    {
        SceneManager.LoadScene("HowToPlayScene"); // Use your exact scene name
    }

    public void LoadLevelsScene()
    {
        SceneManager.LoadScene("LEVELS"); // This should match the name of your LEVELS scene
    }
}
