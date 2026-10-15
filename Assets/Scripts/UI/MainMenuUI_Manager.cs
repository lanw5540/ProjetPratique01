using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenuUI_Manager : MonoBehaviour
{
    [SerializeField] UnityEngine.UI.Image m_Logo;
    [SerializeField] float m_FadeDuration = 2f;

    private void Start()
    {
        m_Logo.color = new Color(m_Logo.color.r, m_Logo.color.g, m_Logo.color.b, 0f);
        StartCoroutine(LogoFadeIn());
    }
    private IEnumerator LogoFadeIn() {         
        float elapsedTime = 0f;
        Color initialColor = m_Logo.color;
        Color targetColor = new Color(initialColor.r, initialColor.g, initialColor.b, 1f);
        while (elapsedTime < m_FadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / m_FadeDuration);
            m_Logo.color = Color.Lerp(initialColor, targetColor, t);
            yield return null;
        }
        m_Logo.color = targetColor;
    }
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
