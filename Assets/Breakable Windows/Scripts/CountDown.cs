using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CountDown : Respawn
{
    [Header("End Game UI")]
    [SerializeField] private EndGameUI_FPS endGameUI_FPS;

    [Header("Timer Settings")]
    [SerializeField] private float startingTime = 120f;
    private float currentTime;

    [Header("UI")]
    [SerializeField] private TMP_Text countdownText;


    private bool timerEnded = false;

    void Start()
    {
        currentTime = startingTime;
    }

    void Update()
    {
        if (timerEnded) return;

        currentTime -= Time.deltaTime;
        countdownText.text = Mathf.Ceil(currentTime).ToString("0s");

        if (currentTime <= 0)
        {
            currentTime = 0;
            timerEnded = true;

            if (endGameUI_FPS != null)
                endGameUI_FPS.ShowEndGameUI();
        }
    }

    // Trigger end game UI if player reaches safe platform
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SafeLine") && !timerEnded)
        {
            timerEnded = true;
            if (endGameUI_FPS != null)
                endGameUI_FPS.ShowEndGameUI();
        }
    }
}
