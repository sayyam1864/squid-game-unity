using UnityEngine;

public class EndPlatform : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EndGameUI_FPS endGameUI_FPS; // Reference to FPS EndGameUI

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Stop player physics
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true; // Freeze player
            }

            // Disable the controller to stop further input
            ThirdPersonRigidbodyController controller = other.GetComponent<ThirdPersonRigidbodyController>();
            if (controller != null)
                controller.enabled = false;

            // Show EndGameUI
            if (endGameUI_FPS != null)
            {
                endGameUI_FPS.ShowEndGameUI(); // Correct method for FPS UI
            }
            else
            {
                Debug.LogWarning("EndGameUI_FPS reference not set in EndPlatform!");
            }
        }
    }
}
