using UnityEngine;

public class DryadsTear : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 20f;
    public int damage = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.linearVelocity = transform.right * speed;
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Enemy"))
        {
            EnemyHP enemy = collider.GetComponent<EnemyHP>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else if (collider.CompareTag("DestroyProjectile"))
        {
            Destroy(gameObject);
        }
    }
}
