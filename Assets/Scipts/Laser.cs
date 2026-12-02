using UnityEngine;

public class Laser : MonoBehaviour
{
    public float speed = 8f;
    public int damage = 1;

    void Start()
    {
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        transform.Translate(
            Vector2.up * speed * Time.deltaTime
        );
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();

            enemy.TakeDamage(damage);

            Destroy(gameObject);
        }

        if (other.CompareTag("Boss"))
        {
            BossController boss =
                other.GetComponent<BossController>();

            boss.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}