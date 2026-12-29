using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class ThirdPersonRigidbodyController : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fallShoutClip;

    [SerializeField] private Animator animator;
    private float currentSpeed;
    private bool wasGrounded;

    [Header("UI")]
    [SerializeField] private TMP_Text livesText;

    [Header("Lives")]
    [SerializeField] private int maxLives = 5;
    private int currentLives;

    [SerializeField] private GameObject endGameUI; // Assign in Inspector

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float acceleration = 15f;
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float groundCheckDistance = 0.12f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    private Rigidbody rb;
    private CapsuleCollider capsule;

    private Vector2 moveInput;
    private bool jumpRequested;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        currentLives = maxLives;
        endGameUI.SetActive(false);
        UpdateLivesUI();
    }

    /* ================= INPUT SYSTEM ================= */
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            animator.SetTrigger("Jump");
            jumpRequested = true;
        }
    }

    /* ================= PHYSICS ================= */
    private void Update()
    {
        UpdateAnimator();
        HandleJump();
    }

    private void FixedUpdate()
    {
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        animator.SetFloat("Speed", horizontalVelocity.magnitude / maxSpeed);
        animator.SetBool("IsGrounded", isGrounded);

        if (jumpRequested)
            animator.SetTrigger("Jump");

        animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
        CheckGrounded();
        HandleMovement();
        LimitSpeed();
        RotatePlayer();
    }

    private void HandleMovement()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();

        Vector3 moveDirection = forward * moveInput.y + right * moveInput.x;
        moveDirection.Normalize();

        if (moveDirection.sqrMagnitude > 0.01f)
            rb.AddForce(moveDirection * acceleration, ForceMode.Acceleration);
    }

    private void HandleJump()
    {
        if (!jumpRequested) return;

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        jumpRequested = false;
    }

    private void LimitSpeed()
    {
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (horizontalVelocity.magnitude > maxSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);
        }
    }

    private void RotatePlayer()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();

        Vector3 moveDirection = forward * moveInput.y + right * moveInput.x;
        if (moveDirection.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }

    /* ================= GROUND CHECK ================= */
    private void CheckGrounded()
    {
        Vector3 origin = transform.position + Vector3.up * 0.05f;
        float rayLength = (capsule.height / 2f) + groundCheckDistance;

        isGrounded = Physics.Raycast(origin, Vector3.down, rayLength, groundLayer, QueryTriggerInteraction.Ignore);
    }

    /* ================= RESPAWN SUPPORT ================= */
    public void Respawn(Vector3 respawnPoint)
    {
        currentLives--;
        UpdateLivesUI();
        Debug.Log("Lives Left: " + currentLives);

        if (currentLives <= 0)
        {
            Die();
            return;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = respawnPoint;
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = $"{currentLives}";
    }

    private void Die()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        enabled = false;

        endGameUI.SetActive(true);
        livesText.gameObject.SetActive(false);

        Debug.Log("GAME OVER");
    }

    private void UpdateAnimator()
    {
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float targetSpeed = horizontalVelocity.magnitude;
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 10f);

        animator.SetFloat("Speed", currentSpeed / maxSpeed);
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
        wasGrounded = isGrounded;

        // Removed old velocity-based falling shout check
    }

    /* ================= AUDIO ================= */
    // Called by Animator Event at start of falling animation
    public void PlayFallShout()
    {
        if (audioSource != null && fallShoutClip != null)
            audioSource.PlayOneShot(fallShoutClip);
    }
}
