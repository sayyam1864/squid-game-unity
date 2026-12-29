using UnityEngine;
using TMPro;
using System.Collections;
using System.Linq;

public class TimerController : MonoBehaviour
{
    [SerializeField] private float startingTime = 124f;
    [SerializeField] private TextMeshProUGUI timerText;

    private float currentTime;
    private bool timerRunning = true;

    private Player player;
    private NPC[] npcs;

    private void Awake()
    {
        currentTime = startingTime;
        timerRunning = false; // ⛔ stopped initially

        player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Player>();
        npcs = GameObject.FindGameObjectsWithTag("NPC")
            .Select(g => g.GetComponent<NPC>())
            .ToArray();
    }


    private void Update()
    {
        if (!timerRunning) return;

        currentTime -= Time.deltaTime;

        // Clamp and display
        currentTime = Mathf.Max(currentTime, 0);
        timerText.text = Mathf.CeilToInt(currentTime).ToString();

        if (currentTime <= 0)
        {
            timerRunning = false;
            HandleTimerEnd();
        }
    }

    public void StartTimer()
    {
        timerRunning = true;
    }

    private void HandleTimerEnd()
    {
        Debug.Log("Time's up! Killing all non-safe characters.");

        // Kill player if not safe
        if (player != null && !player.IsSafe && !player.PlayerIsDead())
        {
            player.KillPlayer();
        }

        // Kill NPCs who are not safe
        foreach (var npc in npcs)
        {
            if (npc != null && !npc.IsSafe && !npc.PlayerIsDead())
            {
                npc.KillPlayer();
            }
        }
    }

    public void ResetTimer()
    {
        currentTime = startingTime;
        timerRunning = true;
    }
}
