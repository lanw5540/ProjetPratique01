using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathSceneController : MonoBehaviour
{
    [SerializeField] private float m_DisplayDuration = 2.5f;
    [SerializeField] private float m_FadeDuration = 1.5f;
    [SerializeField] private string m_MainMenuSceneName = "MainMenu";

    private IEnumerator Start()
    {
        //timeScale survit aux LoadScene: s'il etait a 0, WaitForSeconds ne finissait jamais
        Time.timeScale = 1f;

        yield return new WaitForSecondsRealtime(m_DisplayDuration);

        SceneFader.FadeToScene(m_MainMenuSceneName, m_FadeDuration);
    }
}
