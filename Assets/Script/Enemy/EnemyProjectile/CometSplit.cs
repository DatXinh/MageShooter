using UnityEngine;

public class CometSplit : MonoBehaviour
{
    private GameObject smallOrb;
    private float timer;

    public void Initialize(GameObject orb)
    {
        smallOrb = orb;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 2f)
        {
            Split();
        }
    }

    void Split()
    {
        for (int i = 0; i < 3; i++)
        {
            float angle = -30f + i * 30f; // 3 hướng lệch nhau
            Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.left;
            GameObject b = Instantiate(smallOrb, transform.position, Quaternion.identity);
            Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
            rb.linearVelocity = dir * 6f;
        }
        Destroy(gameObject);
    }
}
