using UnityEngine;
using System.Collections;

public class FrostfireGuardian : MonoBehaviour
{
    public Transform firePoint;
    public GameObject frostShard;     // Mảnh băng nhỏ
    public GameObject mistArrow;      // Mũi tên sương giá
    public GameObject iceCatalyst;    // Ngôi sao băng

    // Tăng tốc độ viên đạn để khó hơn
    public float bulletSpeed = 10f;
    // Rút ngắn delay giữa các pattern để boss tấn công dồn dập hơn
    public float patternDelay = 1.0f;

    private bool isAttacking = false;

    void Start()
    {
        StartCoroutine(PatternController());
    }

    IEnumerator PatternController()
    {
        while (true)
        {
            if (!isAttacking)
            {
                isAttacking = true;

                // đôi khi kích hoạt "overdrive" để tấn công nhanh liên tục
                bool overdrive = (Random.value < 0.18f);

                int pattern = Random.Range(1, 5);
                switch (pattern)
                {
                    case 1:
                        yield return StartCoroutine(Pattern1_Spread(overdrive));
                        break;
                    case 2:
                        yield return StartCoroutine(Pattern2_Burst(overdrive));
                        break;
                    case 3:
                        yield return StartCoroutine(Pattern3_Ring(overdrive));
                        break;
                    case 4:
                        yield return StartCoroutine(Pattern4_Tracking(overdrive));
                        break;
                }

                yield return new WaitForSeconds(patternDelay);
                isAttacking = false;
            }
            yield return null;
        }
    }

    // helper to rotate a vector by degrees
    Vector2 Rotate(Vector2 v, float deg)
    {
        float rad = deg * Mathf.Deg2Rad;
        float ca = Mathf.Cos(rad), sa = Mathf.Sin(rad);
        return new Vector2(v.x * ca - v.y * sa, v.x * sa + v.y * ca);
    }

    // -----------------------------
    // Pattern 1: Bắn tỏa hình nón (frostShard) - sang trái, nhiều viên, đôi khi nhanh hơn
    // -----------------------------
    IEnumerator Pattern1_Spread(bool overdrive = false)
    {
        float fireRate = overdrive ? 0.18f : 0.22f;
        float spread = 80f; // độ mở góc nón (tổng)
        int shots = overdrive ? 20 : 16;

        for (int i = 0; i < shots; i++)
        {
            // baseAngle = 180 => hướng sang trái; +/- spread/2 để tạo nón
            float angle = 180f + Random.Range(-spread / 2f, spread / 2f);
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            // đôi khi lao thẳng sang trái nhanh hơn (tăng khó)
            float speedMul = (Random.value < 0.18f) ? 1.6f : 1f;
            GameObject b = Instantiate(frostShard, firePoint.position, Quaternion.identity);
            Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = dir * bulletSpeed * speedMul;

            // spawn thêm 1 viên phụ với lệch nhỏ để "dày" viên đạn
            if (Random.value < 0.35f)
            {
                Vector2 dir2 = Rotate(dir, Random.Range(-8f, 8f));
                GameObject b2 = Instantiate(frostShard, firePoint.position, Quaternion.identity);
                Rigidbody2D rb2 = b2.GetComponent<Rigidbody2D>();
                if (rb2) rb2.linearVelocity = dir2 * bulletSpeed * 0.9f;
            }

            yield return new WaitForSeconds(fireRate);
        }
    }

    // -----------------------------
    // Pattern 2: Bắn chùm Mist Arrow liên tục - sang trái, nhiều luồng và dày đặc hơn
    // -----------------------------
    IEnumerator Pattern2_Burst(bool overdrive = false)
    {
        float fireRate = overdrive ? 0.10f : 0.14f;
        int shotsPerBurst = overdrive ? 8 : 6;
        int burstCount = overdrive ? 8 : 6;
        float spreadAngle = 14f;

        for (int i = 0; i < burstCount; i++)
        {
            // mỗi burst bắn nhiều viên theo nêm nhỏ, và bắn thêm luồng phụ lệch lên/xuống
            for (int j = 0; j < shotsPerBurst; j++)
            {
                float angle = 180f + Random.Range(-spreadAngle, spreadAngle);
                float rad = angle * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                GameObject b = Instantiate(mistArrow, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb) rb.linearVelocity = dir * bulletSpeed * 1.25f;

                // spawn viên thấp tốc theo vệt để che chỗ né
                if (Random.value < 0.4f)
                {
                    Vector2 dirSlow = Rotate(dir, Random.Range(-6f, 6f));
                    GameObject b2 = Instantiate(mistArrow, firePoint.position + (Vector3)(dirSlow * 0.15f), Quaternion.identity);
                    Rigidbody2D rb2 = b2.GetComponent<Rigidbody2D>();
                    if (rb2) rb2.linearVelocity = dirSlow * bulletSpeed * 0.7f;
                }
            }

            // tạo luồng phụ thẳng hơn hoặc hơi lệch (tăng khó)
            if (Random.value < 0.25f)
            {
                float centerAngle = 180f + Random.Range(-6f, 6f);
                Vector2 centerDir = new Vector2(Mathf.Cos(centerAngle * Mathf.Deg2Rad), Mathf.Sin(centerAngle * Mathf.Deg2Rad));
                for (int k = 0; k < 3; k++)
                {
                    GameObject bp = Instantiate(mistArrow, firePoint.position, Quaternion.identity);
                    Rigidbody2D rbp = bp.GetComponent<Rigidbody2D>();
                    if (rbp) rbp.linearVelocity = Rotate(centerDir, (k - 1) * 6f) * bulletSpeed * 1.4f;
                }
            }

            yield return new WaitForSeconds(fireRate);
        }
    }

    // -----------------------------
    // Pattern 3: Ice Catalyst bắn vòng tròn (xoay) - nhiều vòng hơn, nhanh xoay
    // -----------------------------
    IEnumerator Pattern3_Ring(bool overdrive = false)
    {
        int ringCount = overdrive ? 7 : 5;
        int bulletPerRing = overdrive ? 18 : 14;
        float angleOffset = 0f;
        float ringDelay = overdrive ? 0.45f : 0.55f;

        for (int r = 0; r < ringCount; r++)
        {
            for (int i = 0; i < bulletPerRing; i++)
            {
                float angle = (360f / bulletPerRing) * i + angleOffset;
                float rad = angle * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                GameObject b = Instantiate(iceCatalyst, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb) rb.linearVelocity = dir * (bulletSpeed * 0.85f);
            }

            // giữa các vòng tỉ lệ spawn thêm 1-2 viên rải lẻ để tạo "chướng ngại"
            if (Random.value < 0.4f)
            {
                for (int e = 0; e < 2; e++)
                {
                    float angleE = angleOffset + Random.Range(0f, 360f);
                    Vector2 dirE = new Vector2(Mathf.Cos(angleE * Mathf.Deg2Rad), Mathf.Sin(angleE * Mathf.Deg2Rad));
                    GameObject be = Instantiate(iceCatalyst, firePoint.position, Quaternion.identity);
                    Rigidbody2D rbe = be.GetComponent<Rigidbody2D>();
                    if (rbe) rbe.linearVelocity = dirE * (bulletSpeed * 0.6f);
                }
            }

            angleOffset += overdrive ? 25f : 15f; // vòng sau xoay lệch nhanh hơn nếu overdrive
            yield return new WaitForSeconds(ringDelay);
        }
    }

    // -----------------------------
    // Pattern 4: Bắn FrostShard truy đuổi người chơi - tăng số viên và lệch để khó né
    // -----------------------------
    IEnumerator Pattern4_Tracking(bool overdrive = false)
    {
        float fireRate = overdrive ? 0.32f : 0.48f;
        int burstCount = overdrive ? 10 : 7;
        int shotsPerBurst = 3; // mỗi lần bắn nhiều viên hướng tới người chơi kèm lệch

        for (int i = 0; i < burstCount; i++)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player)
            {
                Vector2 toPlayer = (player.transform.position - firePoint.position).normalized;

                for (int s = 0; s < shotsPerBurst; s++)
                {
                    // tạo spread nhỏ quanh hướng tới người chơi
                    float spread = (s - 1) * 6f + Random.Range(-4f, 4f);
                    Vector2 dir = Rotate(toPlayer, spread);
                    GameObject b = Instantiate(frostShard, firePoint.position, Quaternion.identity);
                    Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                    if (rb) rb.linearVelocity = dir * (bulletSpeed * (1.3f + Random.Range(0f, 0.25f)));
                }
            }
            yield return new WaitForSeconds(fireRate);
        }
    }
}
