using UnityEngine;
using TMPro;
using System.Collections;
using System.Linq;

public class LevelStartCountdown : MonoBehaviour
{
    public TextMeshProUGUI countdownText;  // Assign TMP text
    public Player player;                  // Assign Player
    public Girl girl;                      // Assign Girl
    public TimerController timerController; // Assign TimerController
    public float countdownTime = 3f;

    private NPC[] npcs; // Array to hold all NPCs in the scene

    void Start()
    {
        if (!enabled) return; // IMPORTANT

        player.canMove = false;
        girl.canStartGame = false;

        npcs = GameObject.FindGameObjectsWithTag("NPC")
                         .Select(g => g.GetComponent<NPC>())
                         .ToArray();

        foreach (var npc in npcs)
            npc.canStartGame = false;

        countdownText.gameObject.SetActive(true);
        StartCoroutine(StartCountdown());
    }


    IEnumerator StartCountdown()
    {
        float currentTime = countdownTime;

        while (currentTime > 0)
        {
            countdownText.text = "Game starts in " + Mathf.Ceil(currentTime);
            yield return new WaitForSeconds(1f);
            currentTime -= 1f;
        }

        countdownText.text = "Run!";
        yield return new WaitForSeconds(1f);
        countdownText.gameObject.SetActive(false);

        // ✅ Enable player, girl, and all NPCs
        player.canMove = true;
        girl.canStartGame = true;

        foreach (var npc in npcs)
        {
            npc.canStartGame = true;
            npc.canMove = true;
        }

        // ✅ Start main game timer
        if (timerController != null)
        {
            timerController.ResetTimer();  // Optional: reset to starting time
            timerController.StartTimer();
        }
    }
}
