using UnityEngine;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

public class Girl : MonoBehaviour
{
    [SerializeField] private AudioSource singingAudioSource;
    [SerializeField] private AudioSource rotationAudioSource;
    [SerializeField] private AudioClip girlSingingClip;
    [SerializeField] private AudioClip greenLightClip;
    [SerializeField] private AudioClip redLightClip;

    [SerializeField] private float totalTime = 120f;
    [SerializeField] private float breakTime = 4f;

    [HideInInspector] public bool canStartGame = false;


    private const float INITIAL_SOUND_DURATION = 2.5f; // shorter for more deaths
    private const float FINAL_SOUND_DURATION = 1.2f;

    private float elapsedTime = 0f;
    private bool isPlaying = false;

    private Coroutine rotationCoroutine;
    private Transform headTransform;
    private Player player;
    private bool scanning = false;

    private List<NPC> npcs;
    private Coroutine killRoutine;

    private void Awake()
    {
        if (!singingAudioSource || !rotationAudioSource || !girlSingingClip)
        {
            Debug.LogError("Assign audio sources and clips!");
            return;
        }

        singingAudioSource.clip = girlSingingClip;
        singingAudioSource.loop = false;
        rotationAudioSource.loop = false;

        headTransform = transform.Find("DollHead");
        player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Player>();
        npcs = GameObject.FindGameObjectsWithTag("NPC").Select(g => g.GetComponent<NPC>()).ToList();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (!canStartGame) return; // <-- ADD THIS LINE

        if (elapsedTime < totalTime)
        {
            elapsedTime += Time.deltaTime;

            if (!isPlaying)
            {
                float currentSoundDuration = Mathf.Lerp(INITIAL_SOUND_DURATION, FINAL_SOUND_DURATION, elapsedTime / totalTime);
                singingAudioSource.pitch = INITIAL_SOUND_DURATION / currentSoundDuration;

                singingAudioSource.Play();
                isPlaying = true;

                EventManager.Instance.TriggerEvent("GirlSinging", currentSoundDuration);

                Invoke(nameof(StopSound), currentSoundDuration);
            }
        }
        else
        {
            if (!player.PlayerIsDead()) player.KillPlayer();

            if (killRoutine == null)
                killRoutine = StartCoroutine(KillNPCs(npcs.Where(n => !n.IsSafe).ToList()));

            return;
        }

        if (scanning)
        {
            if (player.IsMoving() && !player.IsSafe)
                player.KillPlayer();
        }
    }


    private void StopSound()
    {
        singingAudioSource.Stop();
        RotateHead(false); // RED LIGHT
        Invoke(nameof(ResumePlayback), breakTime);
    }

    private void ResumePlayback()
    {
        isPlaying = false;
        scanning = false;
        RotateHead(true); // GREEN LIGHT
    }

    private void RotateHead(bool rotateBack)
    {
        if (rotationCoroutine != null) StopCoroutine(rotationCoroutine);

        rotationAudioSource.clip = rotateBack ? greenLightClip : redLightClip;
        rotationAudioSource.Play();

        rotationCoroutine = StartCoroutine(RotateHeadOverTime(0.2f, rotateBack));
    }

    private IEnumerator RotateHeadOverTime(float seconds, bool rotateBack)
    {
        float t = 0f;
        Quaternion start = headTransform.localRotation;
        Quaternion end = rotateBack ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, 180, 0);

        while (t < seconds)
        {
            headTransform.localRotation = Quaternion.Slerp(start, end, t / seconds);
            t += Time.deltaTime;
            yield return null;
        }

        headTransform.localRotation = end;
        scanning = !rotateBack;

        if (scanning)
        {
            EventManager.Instance.TriggerEvent("GirlScanning", null);

            // IMMEDIATE CHECK (no wait)
            yield return null;

            if (killRoutine == null)
            {
                List<NPC> movingNPCs = npcs
                    .Where(n =>
                        !n.IsSafe &&
                        !n.PlayerIsDead() &&
                        (n.IsMoving() || n.ShouldHaveStopped)) // <--- HARSH CHECK
                    .ToList();

                if (movingNPCs.Count > 0)
                    killRoutine = StartCoroutine(KillNPCs(movingNPCs));
            }
        }
    }

    private IEnumerator KillNPCs(List<NPC> npcsToKill)
    {
        foreach (NPC npc in npcsToKill)
        {
            if (!npc.PlayerIsDead() && !npc.IsSafe)
            {
                npc.KillPlayer();
                yield return new WaitForSeconds(Random.Range(0.05f, 0.3f));
            }
        }
        killRoutine = null;
    }

    public bool IsScanning() => scanning;
}
