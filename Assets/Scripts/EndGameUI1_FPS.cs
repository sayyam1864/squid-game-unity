using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGameUI_FPS : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;

    [Header("Buttons")]
    public GameObject restartButton;
    public GameObject mainMenuButton;

    [Header("References")]
    public ThirdPersonRigidbodyController fpsPlayer;

    [Header("Audio")]
    public AudioSource buttonAudioSource;
    public AudioClip buttonClickSound;

    private bool shown = false;
    private System.Action pendingAction;

    private void Awake()
    {
        panel.SetActive(false);

        // Assign button events
        if (restartButton != null)
            restartButton.GetComponent<Button>().onClick.AddListener(RestartLevel);
        if (mainMenuButton != null)
            mainMenuButton.GetComponent<Button>().onClick.AddListener(GoToMainMenu);
    }

    // Call this to display the end game UI (timer ends OR safe platform reached)
    public void ShowEndGameUI()
    {
        if (shown) return;

        shown = true;

        // Stop player
        if (fpsPlayer != null)
        {
            Rigidbody rb = fpsPlayer.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
            fpsPlayer.enabled = false;
        }

        // Show panel and unlock cursor
        panel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Pause game
        Time.timeScale = 0f;
    }

    // ================= BUTTON METHODS =================
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PlayButtonSound(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PlayButtonSound(() => SceneManager.LoadScene(0)); // replace 0 with main menu scene index or name
    }

    // ================= SOUND HANDLER =================
    private void PlayButtonSound(System.Action action)
    {
        pendingAction = action;

        if (buttonAudioSource != null && buttonClickSound != null)
        {
            buttonAudioSource.clip = buttonClickSound;
            buttonAudioSource.Play();
            Invoke(nameof(ExecuteAction), buttonClickSound.length);
        }
        else
        {
            ExecuteAction();
        }
    }

    private void ExecuteAction()
    {
        pendingAction?.Invoke();
    }
}
