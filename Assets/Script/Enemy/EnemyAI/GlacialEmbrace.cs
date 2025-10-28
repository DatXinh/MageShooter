using UnityEngine;
using System.Collections;

public class GlacialEmbrace : MonoBehaviour
{
    [Header("References")]
    public Rigidbody2D rb;
    public GameObject iceSpicke;
    public Transform firePoint;

    [Header("General Settings")]
    public float bulletSpeed = 6f;
    public float patternChangeInterval = 7f;

    public AudioSource OST;

    private int currentPattern = 0;
    private Coroutine activePattern;

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        StartCoroutine(PatternManager());
        OST.Play();
    }

    IEnumerator PatternManager()
    {
        while (true)
        {
            if (activePattern != null)
                StopCoroutine(activePattern);

            switch (currentPattern)
            {
                case 0:
                    activePattern = StartCoroutine(Pattern_SpreadShot());
                    break;
                case 1:
                    activePattern = StartCoroutine(Pattern_RandomConeBurst());
                    break;
                case 2:
                    activePattern = StartCoroutine(Pattern_SineBullets());
                    break;
            }

            yield return new WaitForSeconds(patternChangeInterval);
            currentPattern = (currentPattern + 1) % 3;
        }
    }

    // ──────────────────────────────
    // Pattern 1 – Bắn 3 viên tỏa đều sang trái
    // ──────────────────────────────
    IEnumerator Pattern_SpreadShot()
    {
        float shootInterval = 1.2f;
        float timer = 0f;

        while (timer < patternChangeInterval)
        {
            for (int i = -1; i <= 1; i++)
            {
                GameObject bullet = Instantiate(iceSpicke, firePoint.position, Quaternion.identity);
                Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

                float angleOffset = i * 10f;
                Vector2 shootDir = Quaternion.Euler(0, 0, angleOffset ) * Vector2.left;
                bulletRb.linearVelocity = shootDir * bulletSpeed;
            }

            yield return new WaitForSeconds(shootInterval);
            timer += shootInterval;
        }
    }

    // ──────────────────────────────
    // Pattern 2 – Trong 5s, mỗi 0.3s bắn 1 viên trong góc 45–135° sang trái
    // ──────────────────────────────
    IEnumerator Pattern_RandomConeBurst()
    {
        float duration = 5f;
        float interval = 0.3f;
        float timer = 0f;

        while (timer < duration)
        {
            float randomAngle = Random.Range(45f, 135f);
            // sprite hướng lên nên xoay bù -90
            Vector2 dir = Quaternion.Euler(0, 0, -(randomAngle + 90f)) * Vector2.right;

            GameObject bullet = Instantiate(iceSpicke, firePoint.position, Quaternion.identity);
            Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
            bulletRb.linearVelocity = dir * bulletSpeed;

            yield return new WaitForSeconds(interval);
            timer += interval;
        }
    }

    // ──────────────────────────────
    // Pattern 3 – 5 viên đạn bay hình sin 45–135° sang trái
    // ──────────────────────────────
    IEnumerator Pattern_SineBullets()
    {
        int bulletCount = 5;
        float interval = 0.4f;
        float timer = 0f;

        while (timer < patternChangeInterval)
        {
            for (int i = 0; i < bulletCount; i++)
            {
                float angle = Mathf.Lerp(45f, 135f, i / (float)(bulletCount - 1));
                Vector2 dir = Quaternion.Euler(0, 0, -(angle + 90f)) * Vector2.right;
                GameObject bullet = Instantiate(iceSpicke, firePoint.position, Quaternion.identity);
                SineBullet sine = bullet.AddComponent<SineBullet>();
                sine.Init(dir, bulletSpeed, 1.5f, 3f);
                bullet.transform.rotation = Quaternion.Euler(0, 0, 90);
            }

            yield return new WaitForSeconds(interval);
            timer += interval;
        }
    }
}
