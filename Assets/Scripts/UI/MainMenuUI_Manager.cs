using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI_Manager : MonoBehaviour
{
    public void LoadGame()
    {
        SceneManager.LoadScene("GameProto");
    }
    public void LoadGym()
    {
        SceneManager.LoadScene("Gym");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
