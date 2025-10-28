using UnityEngine;
using System.Collections;

public class ChaosStone : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameObject ChaosOrb;        // Prefab đạn nhỏ
    public GameObject LargeChaosOrb;   // Prefab đạn lớn
    public Transform firePoint;

    private int currentPattern = 0;
    private float patternTimer;
    private float angleOffset;

    private Coroutine currentPatternCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        patternTimer = 0f;
        angleOffset = 0f;
        StartPattern(currentPattern);
    }

    void Update()
    {
        patternTimer += Time.deltaTime;

        // Chuyển pattern mỗi 5 giây
        if (patternTimer >= 5f)
        {
            patternTimer = 0f;
            currentPattern = (currentPattern + 1) % 3;
            StartPattern(currentPattern);
        }
    }

    void StartPattern(int patternIndex)
    {
        if (currentPatternCoroutine != null)
            StopCoroutine(currentPatternCoroutine);

        switch (patternIndex)
        {
            case 0:
                currentPatternCoroutine = StartCoroutine(ChaoticPulse());
                break;
            case 1:
                currentPatternCoroutine = StartCoroutine(ChaosSpiral());
                break;
            case 2:
                currentPatternCoroutine = StartCoroutine(ErraticComet());
                break;
        }
    }

    // Pattern 1: bắn loạn vòng cung
    IEnumerator ChaoticPulse()
    {
        while (currentPattern == 0)
        {
            int bulletCount = 8;
            for (int i = 0; i < bulletCount; i++)
            {
                float baseAngle = Mathf.Lerp(45f, 135f, i / (float)(bulletCount - 1));
                float randomOffset = Random.Range(-10f, 10f);
                float angle = baseAngle + randomOffset;

                Vector2 dir = Quaternion.Euler(0, 0, angle - 90f) * Vector2.left;
                GameObject bullet = Instantiate(ChaosOrb, firePoint.position, Quaternion.identity);
                Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
                if (rbBullet != null)
                    rbBullet.linearVelocity = dir * 6f;
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    // Pattern 2: xoắn ốc
    IEnumerator ChaosSpiral()
    {
        while (currentPattern == 1)
        {
            angleOffset += 10f; // tăng góc xoay
            float angle = angleOffset % 360f;
            Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.left;

            GameObject bullet = Instantiate(ChaosOrb, firePoint.position, Quaternion.identity);
            Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
            if (rbBullet != null)
                rbBullet.linearVelocity = dir * 7f;

            yield return new WaitForSeconds(0.05f);
        }
    }

    // Pattern 3: bắn quả cầu lớn, tách nhỏ sau 2s
    IEnumerator ErraticComet()
    {
        while (currentPattern == 2)
        {
            float angle = Random.Range(60f, 120f);
            Vector2 dir = Quaternion.Euler(0, 0, angle - 90f) * Vector2.left;

            GameObject bigOrb = Instantiate(LargeChaosOrb, firePoint.position, Quaternion.identity);
            Rigidbody2D rbBig = bigOrb.GetComponent<Rigidbody2D>();
            if (rbBig != null)
                rbBig.linearVelocity = dir * 4f;

            // Gọi hàm tách nhỏ sau 2s (CometSplit phải có Initialize)
            var splitter = bigOrb.AddComponent<CometSplit>();
            splitter.Initialize(ChaosOrb);

            yield return new WaitForSeconds(1.2f);
        }
    }
}