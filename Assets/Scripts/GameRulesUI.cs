using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameRulesUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject rulesPanel;

    [Header("Systems To Enable After OK")]
    [SerializeField] private LevelStartCountdown levelStartCountdown;
    [SerializeField] private DollHeadIndicator dollHeadIndicator;
    [SerializeField] private TimerController timerController; // assign in Inspector

    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Text safeUntilText;

    private void Start()
    {
        // Pause everything
        Time.timeScale = 0f;

        rulesPanel.SetActive(true);

        // Disable gameplay systems initially
        if (safeUntilText != null)
            safeUntilText.gameObject.SetActive(false);
        if (levelStartCountdown != null)
            levelStartCountdown.enabled = false;

        if (dollHeadIndicator != null)
            dollHeadIndicator.gameObject.SetActive(false);

        if (timerText != null)
            timerText.enabled = false;
    }

    public void OnOKButtonClicked()
    {
        // Hide rules
        rulesPanel.SetActive(false);

        // Resume game
        Time.timeScale = 1f;

        // Enable systems
        if (safeUntilText != null)
            safeUntilText.gameObject.SetActive(true);
        if (levelStartCountdown != null)
            levelStartCountdown.enabled = true;

        if (dollHeadIndicator != null)
            dollHeadIndicator.gameObject.SetActive(true);

        if (timerController != null)
        {
            timerController.StartTimer(); // start countdown
        }


        if (timerText != null)
            timerText.enabled = true;
    }
}
