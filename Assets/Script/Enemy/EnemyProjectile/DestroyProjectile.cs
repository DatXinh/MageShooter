using UnityEngine;

public class DestroyProjectile : MonoBehaviour
{
    public float lifetime = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("DestroyProjectile"))
        {
            Destroy(gameObject);
        }
    }
}
