using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioSource buttonSound;

#if UNITY_WEBGL && !UNITY_EDITOR
    // A browser tab cannot be closed by the game, so hide the Quit button there.
    void Start()
    {
        foreach (var button in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
        {
            for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
            {
                if (button.onClick.GetPersistentMethodName(i) == nameof(QuitGame))
                    button.gameObject.SetActive(false);
            }
        }
    }
#endif

    public void PlayGame()
    {
        buttonSound.Play();
        Invoke("LoadGameScene", buttonSound.clip.length);
    }

    public void QuitGame()
    {
        buttonSound.Play();
        Invoke("QuitApplication", buttonSound.clip.length);
    }

    void LoadGameScene()
    {
        SceneManager.LoadScene(1);   // Game scene (index 1)
    }

    void QuitApplication()
    {
        #if UNITY_EDITOR
        // Exit Play Mode in Unity Editor
        EditorApplication.isPlaying = false;
        #else
        // Quit the built game
        Application.Quit();
        #endif
    }
}
