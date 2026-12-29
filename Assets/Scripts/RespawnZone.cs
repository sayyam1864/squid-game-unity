using UnityEngine;

public class RespawnZone : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var controller = other.GetComponent<ThirdPersonRigidbodyController>();
            if (controller != null)
            {
                controller.Respawn(respawnPoint.position);
            }
        }
    }
}
