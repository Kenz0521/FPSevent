using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MuzzleFlashEffect : MonoBehaviour
{
    [SerializeField] ParticleSystem muzzleFlash;

    void OnEnable()
    {
        Gun.OnGunFired += PlayFlash;
    }

    void OnDisable()
    {
        Gun.OnGunFired -= PlayFlash;
    }

    void PlayFlash()
    {
        muzzleFlash.Play();
    }
}
