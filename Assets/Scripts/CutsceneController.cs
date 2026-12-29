using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class CutsceneController : MonoBehaviour
{
    [Header("Cutscene Settings")]
    [SerializeField] private float cutsceneDuration = 105f; // length of cutscene in seconds
    [SerializeField] private int levelSceneIndex = 4; // build index of level scene

    [Header("UI Elements")]
    [SerializeField] private Button skipButton; // drag your SkipButton here
    [SerializeField] private Image fadeImage; // drag your FadeImage here
    [SerializeField] private float fadeDuration = 1f; // fade time in seconds

    private void Start()
    {
        // Hook skip button
        if (skipButton != null)
            skipButton.onClick.AddListener(SkipCutscene);

        // Start cutscene automatically
        StartCoroutine(PlayCutscene());
    }

    private IEnumerator PlayCutscene()
    {
        // Wait for the cutscene duration
        yield return new WaitForSeconds(cutsceneDuration);

        // Fade out and load level
        yield return StartCoroutine(FadeOutAndLoadLevel());
    }

    public void SkipCutscene()
    {
        StopAllCoroutines(); // stop automatic cutscene timer
        StartCoroutine(FadeOutAndLoadLevel());
    }

    private IEnumerator FadeOutAndLoadLevel()
    {
        float elapsed = 0f;
        Color color = fadeImage.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Clamp01(elapsed / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        SceneManager.LoadScene(levelSceneIndex);
    }
}
