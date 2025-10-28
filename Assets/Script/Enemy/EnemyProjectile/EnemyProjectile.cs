using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Hurtbox hurtbox = collision.GetComponent<Hurtbox>();
            if (hurtbox != null)
            {
                hurtbox.hurtPlayer(1);
            }
            Destroy(gameObject);
        }
    }
}
