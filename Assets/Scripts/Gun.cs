using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    // EVENTS
    public static Action<int> OnAmmoChanged;
    public static Action OnGunFired;

    // references
    [SerializeField] Transform gunBarrelEnd;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Animator anim;

    // stats
    [SerializeField] int maxAmmo;
    [SerializeField] float timeBetweenShots = 0.1f;

    // private variables
    int ammo;
    float elapsed = 0;

    void Start()
    {
        ammo = maxAmmo;

        // notify UI at start
        OnAmmoChanged?.Invoke(ammo);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
    }

    public bool AttemptFire()
    {
        if (ammo <= 0)
        {
            return false;
        }

        if (elapsed < timeBetweenShots)
        {
            return false;
        }

        Debug.Log("Bang");
        Instantiate(bulletPrefab, gunBarrelEnd.transform.position, gunBarrelEnd.rotation);
        anim.SetTrigger("shoot");

        elapsed = 0; 
        ammo -= 1;

        // EVENTS
        OnAmmoChanged?.Invoke(ammo);
        OnGunFired?.Invoke();

        return true;
    }

    public void AddAmmo(int amount)
    {
        ammo += amount;

        // EVENT
        OnAmmoChanged?.Invoke(ammo);
    }
}
