using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoRefillStation : MonoBehaviour
{
    private bool playerNearby = false;

    private void OnEnable()
    {
        FPSController.OnInteract += HandleInteract;
    }

    private void OnDisable()
    {
        FPSController.OnInteract -= HandleInteract;
    }

    void HandleInteract()
    {
        if (!playerNearby) return;

        // refill ammo
        FPSController player = FindObjectOfType<FPSController>();
        player.IncreaseAmmo(10);

        // destroy after use
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            // remove when player leaves
            Destroy(gameObject);
        }
    }
}