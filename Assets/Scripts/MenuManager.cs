using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField]
    string menuScene = "MenuScene";
    [SerializeField]
    string gameScene = "GameScene";
    [SerializeField]
    string creditScene = "CreditScene";

    public void StartGame()
    {
        SceneManager.LoadScene(gameScene);
    }

    public void Credits()
    {
        SceneManager.LoadScene(creditScene);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(menuScene);
    }

    public void QuitButton()
    {
        // Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }
}
