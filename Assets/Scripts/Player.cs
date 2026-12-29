using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    // Movement fields
    [Header("Death Effects")]
    [SerializeField] private GameObject bloodDecalPrefab;

    [SerializeField] EndGameUI endGameUI;

    [Header("Death Effects")]
    [SerializeField] private GameObject bloodParticlesPrefab;
    [SerializeField] private Transform bloodSpawnPoint;

    protected Vector3 currentMovement;
    protected Vector2 currentMovementInput;

    protected Rigidbody characterController;
    protected Animator playerAnimator;

    [HideInInspector] public bool canMove = false; // Disabled until countdown ends

    [SerializeField] private float acceleration = 10f;
    [SerializeField] protected float maxSpeed = 5f;
    [SerializeField] private float deceleration = 10f;

    // Audio
    private AudioSource gunshotAudioSource;

    // Safe line logic
    private bool hasCrossedSafeLine = false;   // Can be killed only after this
    public bool HasCrossedSafeLine => hasCrossedSafeLine;

    private bool isSafe = false; // TRUE after RedLine/Finish line
    public bool IsSafe => isSafe;

    protected virtual void OnEnable() { }

    private void Awake()
    {
        characterController = GetComponent<Rigidbody>();
        playerAnimator = GetComponent<Animator>();

        gunshotAudioSource = GetComponent<AudioSource>();
        if (gunshotAudioSource != null)
        {
            gunshotAudioSource.playOnAwake = false;
            gunshotAudioSource.loop = false;
        }
    }

    private void FixedUpdate()
    {
        PlayerMovement();
    }

    // INPUT
    public void OnMove(InputValue input)
    {
        if (!canMove || PlayerIsDead())
        {
            currentMovementInput = Vector2.zero;
            return;
        }

        currentMovementInput = input.Get<Vector2>();

        bool isMoving = currentMovementInput != Vector2.zero;
        playerAnimator.SetBool("Running", isMoving);
        playerAnimator.SetBool("Stopping", !isMoving);

        currentMovement.x = currentMovementInput.x;
        currentMovement.z = currentMovementInput.y;
    }

    // MOVEMENT + ROTATION
    private void PlayerMovement()
    {
        if (!canMove || PlayerIsDead())
            return;

        // ROTATE TOWARD MOVEMENT DIRECTION
        if (currentMovement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(currentMovement);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * 10f
            );
        }

        // ADD FORCE WHEN MOVING
        if (currentMovement != Vector3.zero)
        {
            characterController.AddForce(
                currentMovement * acceleration,
                ForceMode.Acceleration
            );
        }
        else
        {
            // DECELERATION (SAFE)
            Vector3 horizontalVel = new Vector3(
                characterController.linearVelocity.x,
                0f,
                characterController.linearVelocity.z
            );

            if (horizontalVel.magnitude > 0.01f)
            {
                characterController.AddForce(
                    -horizontalVel.normalized * deceleration,
                    ForceMode.Acceleration
                );
            }
        }

        // LIMIT SPEED (HORIZONTAL ONLY)
        Vector3 horizontalVelocity = new Vector3(
            characterController.linearVelocity.x,
            0f,
            characterController.linearVelocity.z
        );

        if (horizontalVelocity.magnitude > maxSpeed)
        {
            Vector3 limited =
                horizontalVelocity.normalized * maxSpeed;

            characterController.linearVelocity = new Vector3(
                limited.x,
                characterController.linearVelocity.y,
                limited.z
            );
        }

        // STOP COMPLETELY (NO SNAP-BACK)
        if (horizontalVelocity.magnitude < 0.1f)
        {
            characterController.linearVelocity = new Vector3(
                0f,
                characterController.linearVelocity.y,
                0f
            );
        }
    }

    private bool IsMagnitudeLowerThan(float minimumMagnitude = 0.1f)
    {
        return characterController.linearVelocity.magnitude < minimumMagnitude;
    }

    public bool IsMoving()
    {
        return characterController.linearVelocity.magnitude > 0.05f;
    }

    public bool PlayerIsDead()
    {
        return playerAnimator.GetBool("die");
    }

    // KILL LOGIC — Only allowed AFTER SafeLine
    public virtual void KillPlayer()
    {
        if (!hasCrossedSafeLine)
            return;

        if (PlayerIsDead())
            return;

        playerAnimator.SetBool("die", true);
        SpawnBlood();
        SpawnBloodDecal();

        if (gunshotAudioSource != null)
            gunshotAudioSource.Play();

        characterController.linearVelocity = Vector3.zero;
        characterController.angularVelocity = Vector3.zero;
        characterController.isKinematic = true;

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        currentMovement = Vector3.zero;
        currentMovementInput = Vector2.zero;

        playerAnimator.SetBool("Running", false);
        playerAnimator.SetBool("Stopping", false);
    }

    private void SpawnBlood()
    {
        if (bloodParticlesPrefab == null) return;

        Transform spawnPoint = bloodSpawnPoint != null ? bloodSpawnPoint : transform;

        Instantiate(
            bloodParticlesPrefab,
            spawnPoint.position,
            Quaternion.identity
        );
    }

    private void SpawnBloodDecal()
    {
        if (bloodDecalPrefab == null) return;

        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out hit, 3f))
        {
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0, 360f), 0f);
            GameObject decal = Instantiate(
                bloodDecalPrefab,
                hit.point + Vector3.up * 0.01f,
                rotation
            );

            float scale = Random.Range(0.7f, 1.2f);
            decal.transform.localScale *= scale;
        }
    }

    // SAFE LINE TRIGGER
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SafeLine"))
        {
            hasCrossedSafeLine = true;
            Debug.Log("Player crossed SafeLine — Can now be killed.");
        }

        if (other.CompareTag("RedLine"))
        {
            isSafe = true;

            if (endGameUI != null)
            {
                endGameUI.OnLevelCompleted();
            }
        }
    }
}
