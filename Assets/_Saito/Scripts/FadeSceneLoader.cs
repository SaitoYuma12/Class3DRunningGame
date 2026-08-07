using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FadeSceneLoader : MonoBehaviour
{
    public static FadeSceneLoader instance {  get; private set; }

    [SerializeField] private Image fadePanel;
    [SerializeField] private float fadeDuration = 1.5f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void CallCoroutine(int sceneIndex)
    {
        StartCoroutine(FadeOutAndIn(sceneIndex));
    }
    /// <summary>
    /// フェードアウトとフェードインを順番にする
    /// </summary>
    /// <param name="sceneIndex"></param>
    /// <returns></returns>
    public IEnumerator FadeOutAndIn(int sceneIndex)
    {
        fadePanel.enabled = true;
        float elapsedTime = 0.0f;
        Color startColor = fadePanel.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 1.0f);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);
            fadePanel.color = Color.Lerp(startColor, endColor, t);
            yield return null;
        }

        fadePanel.color = endColor;
        SceneManager.LoadScene(sceneIndex);

        elapsedTime = 0.0f;
        startColor = fadePanel.color;
        endColor = new Color(startColor.r, startColor.g, startColor.b, 0.0f);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime/ fadeDuration);
            fadePanel.color = Color.Lerp(startColor , endColor, t);
            yield return null;
        }
        fadePanel.color = endColor;
        fadePanel.enabled = false;
    }
}
