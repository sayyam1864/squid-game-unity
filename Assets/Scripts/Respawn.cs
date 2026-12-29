using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    [SerializeField] private Rigidbody playerRb;       // assign the player's Rigidbody
    [SerializeField] private Transform respawnPoint;
    protected float countDies = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody == playerRb)
        {
            // Reset velocity
            playerRb.linearVelocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;

            // Teleport player safely
            playerRb.position = respawnPoint.position;

            countDies++;
            Debug.LogWarning(countDies + " deaths");
        }
    }
}
