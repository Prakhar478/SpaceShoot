using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Slider healthBar;
    public TextMeshProUGUI healthText;

    public GameObject shieldEffect;
    public float shieldDuration = 5f;

    private bool shieldActive = false;

    void Start()
    {
        currentHealth = maxHealth;

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;

        shieldEffect.SetActive(false);

        UpdateHealth();
    }

    public void TakeDamage(int damage)
    {
        if (shieldActive)
        {
            return;
        }

        currentHealth = currentHealth - damage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHealth();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth = currentHealth + amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateHealth();
    }

    public void ActivateShield()
    {
        StopCoroutine("Shield");

        StartCoroutine("Shield");
    }

    IEnumerator Shield()
    {
        shieldActive = true;

        shieldEffect.SetActive(true);

        yield return new WaitForSeconds(shieldDuration);

        shieldActive = false;

        shieldEffect.SetActive(false);
    }

    void UpdateHealth()
    {
        healthBar.value = currentHealth;

        healthText.text =
            currentHealth + " / " + maxHealth;
    }

    void Die()
    {
        GameManager gameManager =
            FindAnyObjectByType<GameManager>();

        gameManager.PlayerDied();

        Destroy(gameObject);
    }
}