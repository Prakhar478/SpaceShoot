using UnityEngine;
using System.Collections;

public class PlayerShooting : MonoBehaviour
{
    public GameObject normalLaser;
    public GameObject multiLaser;
    public GameObject damageLaser;

    public Transform firePoint;

    public float fireRate = 0.5f;
    public float multiDuration = 8f;
    public float damageDuration = 10f;
    public float multiAngle = 20f;

    public AudioClip shootSound;
    private AudioSource audioSource;

    private float nextFireTime;

    private bool multiActive = false;
    private bool damageActive = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Shoot();

            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        GameObject laser;

        audioSource.PlayOneShot(shootSound);

        if (damageActive)
        {
            laser = damageLaser;
        }
        else if (multiActive)
        {
            laser = multiLaser;
        }
        else
        {
            laser = normalLaser;
        }

        if (multiActive)
        {
            Instantiate(
                laser,
                firePoint.position,
                Quaternion.Euler(0, 0, 0)
            );

            Instantiate(
                laser,
                firePoint.position,
                Quaternion.Euler(0, 0, multiAngle)
            );

            Instantiate(
                laser,
                firePoint.position,
                Quaternion.Euler(0, 0, -multiAngle)
            );
        }
        else
        {
            Instantiate(
                laser,
                firePoint.position,
                Quaternion.identity
            );
        }
    }

    public void ActivateMultiShot()
    {
        StopCoroutine("MultiShot");
        StartCoroutine("MultiShot");
    }

    IEnumerator MultiShot()
    {
        multiActive = true;

        yield return new WaitForSeconds(multiDuration);

        multiActive = false;
    }

    public void ActivateDamageBoost()
    {
        StopCoroutine("DamageBoost");
        StartCoroutine("DamageBoost");
    }

    IEnumerator DamageBoost()
    {
        damageActive = true;

        yield return new WaitForSeconds(damageDuration);

        damageActive = false;
    }
}