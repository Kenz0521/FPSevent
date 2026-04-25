using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static Action<int> OnPlayerDamaged;

    [SerializeField] int maxHealth = 100;
    int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // prevent going below 0
        if (currentHealth < 0)
            currentHealth = 0;

        // EVENT
        OnPlayerDamaged?.Invoke(currentHealth);
    }
}
