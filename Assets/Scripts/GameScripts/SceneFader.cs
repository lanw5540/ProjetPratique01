using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    private Image m_FadeImage;

    public static void FadeToScene(string sceneName, float duration)
    {
        GameObject faderObject = new GameObject("SceneFader");
        DontDestroyOnLoad(faderObject);
        SceneFader fader = faderObject.AddComponent<SceneFader>();
        fader.CreateOverlay();
        fader.StartCoroutine(fader.FadeOut(sceneName, duration));
    }

    private void CreateOverlay()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;

        GameObject imageObject = new GameObject("FadeImage");
        imageObject.transform.SetParent(transform, false);

        m_FadeImage = imageObject.AddComponent<Image>();
        m_FadeImage.color = new Color(0f, 0f, 0f, 0f);

        RectTransform rect = m_FadeImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private IEnumerator FadeOut(string sceneName, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            m_FadeImage.color = new Color(0f, 0f, 0f, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        m_FadeImage.color = Color.black;
        SceneManager.LoadScene(sceneName);
        Destroy(gameObject);
    }
}
