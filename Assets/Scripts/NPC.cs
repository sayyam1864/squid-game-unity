using UnityEngine;
using System.Collections;

public class NPC : Player
{
    [HideInInspector] public bool canStartGame = false;

    [Header("NPC Movement Settings")]
    [SerializeField] private float minSpeed = 1f;

    [Header("Stop Timing Settings")]
    [SerializeField] private float earlyStopChance = 0.9f;
    [SerializeField] private float lateStopChance = 0.1f;

    public bool ShouldHaveStopped => shouldMove;

    private bool shouldMove = false;
    private float moveSpeed;
    private float stopDelay;
    private bool hasStopped = false;

    private bool deathLocked = false;

    private Rigidbody rb;

    // ────────────────────────────────
    protected override void OnEnable()
    {
        base.OnEnable();

        EventManager.Instance.Subscribe("GirlSinging", OnGirlSinging);
        EventManager.Instance.Subscribe("GirlScanning", OnGirlScanning);

        rb = GetComponent<Rigidbody>();
        characterController = rb; // ensure PlayerMovement works
    }

    private void OnDisable()
    {
        EventManager.Instance.Unsubscribe("GirlSinging", OnGirlSinging);
        EventManager.Instance.Unsubscribe("GirlScanning", OnGirlScanning);
    }

    private void Update()
    {
        // Freeze AFTER KillPlayer() finishes
        if (PlayerIsDead() && !deathLocked)
        {
            deathLocked = true;
            StartCoroutine(FreezeAfterDeath());
        }
    }

    // ────────────────────────────────
    private void OnGirlSinging(object message)
    {
        if (!canStartGame) return;
        if (PlayerIsDead() || IsSafe) return;

        hasStopped = false;
        shouldMove = true;

        moveSpeed = Random.Range(minSpeed, maxSpeed);

        float rand = Random.value;

        if (rand < earlyStopChance)
            stopDelay = Random.Range(0.5f, 2f);
        else if (rand < earlyStopChance + (1f - earlyStopChance - lateStopChance))
            stopDelay = Random.Range(1f, 2f);
        else
            stopDelay = Random.Range(1f, 2f);

        StartCoroutine(NPCBehavior());
    }

    private void OnGirlScanning(object message)
    {
        if (!canStartGame) return;
        if (PlayerIsDead() || IsSafe) return;

        if (!hasStopped)
            shouldMove = false;
    }

    // ────────────────────────────────
    private IEnumerator NPCBehavior()
    {
        playerAnimator.SetBool("Running", true);

        float elapsed = 0f;

        while (shouldMove && !PlayerIsDead() && !IsSafe)
        {
            currentMovement = transform.forward * moveSpeed;

            elapsed += Time.deltaTime;

            if (elapsed >= stopDelay)
            {
                shouldMove = false;
                hasStopped = true;
            }

            yield return null;
        }

        currentMovement = Vector3.zero;
        playerAnimator.SetBool("Running", false);
    }

    // ────────────────────────────────
    private IEnumerator FreezeAfterDeath()
    {
        yield return null; // wait 1 frame so blood can spawn

        shouldMove = false;
        hasStopped = true;
        currentMovement = Vector3.zero;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    // ────────────────────────────────
    public override void KillPlayer()
    {
        if (PlayerIsDead())
            return;

        base.KillPlayer(); // executes blood logic
    }

    public new bool IsMoving()
    {
        if (rb != null)
            return rb.linearVelocity.magnitude > 0.2f;

        return false;
    }
}
