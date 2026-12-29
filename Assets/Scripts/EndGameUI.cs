using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndGameUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;

    [Header("Buttons")]
    public GameObject nextLevelButton;
    public GameObject restartButton;

    [Header("References")]
    public Player player;

    [Header("Audio")]
    public AudioSource buttonAudioSource;
    public AudioClip buttonClickSound;

    [Header("Delays")]
    public float deathUIPopupDelay = 4f; // ⏱ Delay after death

    private bool shown = false;
    private bool deathDetected = false;
    private System.Action pendingAction;

    private void Awake()
    {
        panel.SetActive(false);

        if (buttonAudioSource != null)
        {
            buttonAudioSource.playOnAwake = false;
            buttonAudioSource.loop = false;
        }
    }

    private void Update()
    {
        if (shown || deathDetected) return;

        // ❌ PLAYER DIED → START DELAY
        if (player != null && player.PlayerIsDead())
        {
            deathDetected = true;
            StartCoroutine(ShowLoseUIAfterDelay());
        }
    }

    // ✅ PLAYER FINISHED → WIN (IMMEDIATE)
    public void OnLevelCompleted()
    {
        if (shown) return;
        ShowWinUI();
    }

    // ================= UI STATES =================

    private void ShowWinUI()
    {
        shown = true;

        nextLevelButton.SetActive(true);
        restartButton.SetActive(true);

        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    private IEnumerator ShowLoseUIAfterDelay()
    {
        yield return new WaitForSeconds(deathUIPopupDelay);
        ShowLoseUI();
    }

    private void ShowLoseUI()
    {
        if (shown) return;

        shown = true;

        nextLevelButton.SetActive(false); // ❌ No next level on lose
        restartButton.SetActive(true);

        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    // ================= BUTTON EVENTS =================

    public void NextLevel()
    {
        PlayButtonSound(() =>
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

            if (nextIndex < SceneManager.sceneCountInBuildSettings)
                SceneManager.LoadScene(nextIndex);
            else
                SceneManager.LoadScene(0);
        });
    }

    public void RestartLevel()
    {
        PlayButtonSound(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });
    }

    public void GoToMainMenu()
    {
        PlayButtonSound(() =>
        {
            SceneManager.LoadScene(0);
        });
    }

    // ================= SOUND HANDLER =================

    private void PlayButtonSound(System.Action action)
    {
        Time.timeScale = 1f;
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
