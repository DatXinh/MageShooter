using UnityEngine;
using System.Collections;

public class AbyssHeart : MonoBehaviour
{
    public Transform firePoint;
    public GameObject darkBlueBlade;
    public GameObject darkPurpleBlade;
    public GameObject redSlash;
    public GameObject darkShard;
    public GameObject emptySoul;

    // giảm một chút để dễ hơn
    public float bulletSpeed = 8f;
    // tăng interval giữa pattern để đỡ dồn dập
    public float patternDelay = 1.35f;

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

                int pattern = Random.Range(1, 6);
                switch (pattern)
                {
                    case 1:
                        yield return StartCoroutine(Pattern1_VoidWaves());
                        break;
                    case 2:
                        yield return StartCoroutine(Pattern2_DarkSpiral());
                        break;
                    case 3:
                        yield return StartCoroutine(Pattern3_BloodSlashRain());
                        break;
                    case 4:
                        yield return StartCoroutine(Pattern4_ShardBarrage());
                        break;
                    case 5:
                        yield return StartCoroutine(Pattern5_EmptySouls());
                        break;
                }

                yield return new WaitForSeconds(patternDelay * Random.Range(0.95f, 1.1f));
                isAttacking = false;
            }
            yield return null;
        }
    }

    // helper: nhẹ nhàng xoay vector
    Vector2 Rotate(Vector2 v, float deg)
    {
        float rad = deg * Mathf.Deg2Rad;
        float ca = Mathf.Cos(rad), sa = Mathf.Sin(rad);
        return new Vector2(v.x * ca - v.y * sa, v.x * sa + v.y * ca);
    }

    // Helper: điều chỉnh quỹ đạo của Rigidbody2D về phía mục tiêu trong thời gian
    IEnumerator AdjustTrajectory(Rigidbody2D rb, Transform target, float duration, float turnSpeed)
    {
        if (rb == null || target == null) yield break;
        float t = 0f;
        while (t < duration && rb != null)
        {
            Vector2 curVel = rb.linearVelocity;
            if (curVel.sqrMagnitude < 0.001f) yield break;
            Vector2 desired = ((Vector2)target.position - (Vector2)rb.position).normalized;
            Vector2 newDir = Vector2.Lerp(curVel.normalized, desired, Time.deltaTime * turnSpeed).normalized;
            rb.linearVelocity = newDir * curVel.magnitude;
            t += Time.deltaTime;
            yield return null;
        }
    }

    // Helper: sau delay phân tách viên đạn thành 2-3 viên lệch
    IEnumerator SplitAfterDelay(GameObject prefab, Vector2 pos, Vector2 baseDir, float speed, float delay, int pieces)
    {
        yield return new WaitForSeconds(delay);
        for (int i = 0; i < pieces; i++)
        {
            float off = Mathf.Lerp(-12f, 12f, (pieces == 1) ? 0.5f : (i / (float)(pieces - 1)));
            Vector2 dir = Rotate(baseDir, off + Random.Range(-4f, 4f));
            GameObject b = Instantiate(prefab, pos, Quaternion.identity);
            Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = dir * speed * Random.Range(0.9f, 1.05f);
        }
    }

    // --------------------------------------------------------------------
    // ⚫ Pattern 1: "Void Waves" — nhiều luồng hơn, xen kẽ giật, có split & slight homing
    // --------------------------------------------------------------------
    IEnumerator Pattern1_VoidWaves()
    {
        float fireRate = 0.22f;
        int waveCount = 6;
        for (int i = 0; i < waveCount; i++)
        {
            int columns = 5;
            float sway = Mathf.Sin(Time.time * 3f + i) * 6f;
            for (int j = 0; j < columns; j++)
            {
                float angle = 180f + (j - (columns - 1) / 2f) * 8f + sway + Random.Range(-4f, 4f);
                float rad = angle * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                GameObject b = Instantiate(darkBlueBlade, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                float speed = bulletSpeed * Random.Range(0.95f, 1.2f);
                if (rb) rb.linearVelocity = dir * speed;

                // thỉnh thoảng các viên giữa có split sau 0.4s
                if (Random.value < 0.15f && rb != null)
                {
                    StartCoroutine(SplitAfterDelay(darkShard, (Vector2)firePoint.position, dir, bulletSpeed * 0.85f, 0.4f, 2));
                }

                // đôi khi viên giữa dò nhẹ người chơi
                if (Random.value < 0.12f)
                {
                    GameObject pl = GameObject.FindGameObjectWithTag("Player");
                    if (pl && rb != null)
                        StartCoroutine(AdjustTrajectory(rb, pl.transform, 0.9f, 1.6f));
                }
            }

            // xen kẽ luồng nhanh thẳng sang trái để "đóng cửa"
            if (i % 4 == 3)
            {
                for (int k = 0; k < 2; k++)
                {
                    GameObject b2 = Instantiate(darkBlueBlade, firePoint.position, Quaternion.identity);
                    Rigidbody2D rb2 = b2.GetComponent<Rigidbody2D>();
                    if (rb2) rb2.linearVelocity = (Vector2.left + Vector2.up * Random.Range(-0.12f, 0.12f)).normalized * bulletSpeed * 1.3f;
                }
            }

            yield return new WaitForSeconds(fireRate * Random.Range(0.95f, 1.05f));
        }
    }

    // --------------------------------------------------------------------
    // 💜 Pattern 2: "Dark Spiral" — vòng nhiều hơn, ring chồng chéo, một số vòng có trung tâm dày đặc
    // --------------------------------------------------------------------
    IEnumerator Pattern2_DarkSpiral()
    {
        int ringCount = 6;
        int bulletsPerRing = 12;
        float spin = 0f;
        for (int r = 0; r < ringCount; r++)
        {
            // đôi khi làm ring dày đặc ở giữa
            bool denseCenter = (Random.value < 0.2f);
            for (int i = 0; i < bulletsPerRing; i++)
            {
                float angle = 180f + (360f / bulletsPerRing) * i + spin + Random.Range(-4f, 4f);
                float rad = angle * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                GameObject b = Instantiate(darkPurpleBlade, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                float speed = bulletSpeed * (denseCenter ? 1.1f : 0.8f) * Random.Range(0.98f, 1.08f);
                if (rb) rb.linearVelocity = dir * speed;

                // ring dày sẽ có vài viên dò người chơi
                if (denseCenter && Random.value < 0.15f)
                {
                    GameObject pl = GameObject.FindGameObjectWithTag("Player");
                    if (pl && rb != null) StartCoroutine(AdjustTrajectory(rb, pl.transform, 0.9f, 1.8f));
                }
            }

            // chồng ring nhanh (giảm delay), tăng spin
            spin += Random.Range(12f, 20f);
            yield return new WaitForSeconds(Random.Range(0.22f, 0.34f));
        }
    }

    // --------------------------------------------------------------------
    // 🔴 Pattern 3: "Blood Slash Rain" — mưa rộng hơn, spawn ở nhiều cao độ, có viên rớt chậm sau đó lao
    // --------------------------------------------------------------------
    IEnumerator Pattern3_BloodSlashRain()
    {
        int waves = 6;
        int countPerWave = 6;
        float xOffsetRange = 4f;

        for (int i = 0; i < waves; i++)
        {
            for (int j = 0; j < countPerWave; j++)
            {
                Vector2 spawnPos = firePoint.position + new Vector3(Random.Range(2f, 6f), Random.Range(-xOffsetRange, xOffsetRange));
                GameObject b = Instantiate(redSlash, spawnPos, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb) rb.linearVelocity = Vector2.left * (bulletSpeed * Random.Range(0.8f, 1.0f));

                // một số viên ban đầu rớt chậm rồi lao ngang để gây bất ngờ
                if (Random.value < 0.18f)
                {
                    if (rb) StartCoroutine(RainThenDash(rb, Random.Range(0.35f, 0.6f)));
                }

                // spawn đôi để che chỗ né
                if (Random.value < 0.18f)
                {
                    Vector2 p2 = spawnPos + new Vector2(0f, Random.Range(-0.6f, 0.6f));
                    GameObject b2 = Instantiate(redSlash, p2, Quaternion.identity);
                    Rigidbody2D rb2 = b2.GetComponent<Rigidbody2D>();
                    if (rb2) rb2.linearVelocity = Vector2.left * (bulletSpeed * Random.Range(0.75f, 0.95f));
                }
            }
            yield return new WaitForSeconds(Random.Range(0.34f, 0.48f));
        }
    }

    IEnumerator RainThenDash(Rigidbody2D rb, float wait)
    {
        if (rb == null) yield break;
        // rớt chậm
        rb.linearVelocity = Vector2.left * (bulletSpeed * 0.35f);
        yield return new WaitForSeconds(wait);
        // lao ngang với chút nhiễu y
        rb.linearVelocity = (Vector2.left + Vector2.up * Random.Range(-0.12f, 0.12f)).normalized * bulletSpeed * Random.Range(1.0f, 1.3f);
    }

    // --------------------------------------------------------------------
    // 💠 Pattern 4: "Shard Barrage" — liên tục, xen kẽ nhiều layer, có luồng tập trung
    // --------------------------------------------------------------------
    IEnumerator Pattern4_ShardBarrage()
    {
        int burstCount = 8;
        float fireRate = 0.18f;
        float spread = 14f;

        for (int i = 0; i < burstCount; i++)
        {
            // mỗi burst có một luồng dày trung tâm
            bool focused = (Random.value < 0.18f);
            for (int j = -2; j <= 2; j++)
            {
                float angle = 180f + j * spread + (focused ? Random.Range(-2f, 2f) : Random.Range(-6f, 6f));
                float rad = angle * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                GameObject b = Instantiate(darkShard, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb) rb.linearVelocity = dir * (bulletSpeed * (focused ? 1.2f : 1.0f));

                // đôi khi viên phụ jitter để khó né
                if (Random.value < 0.12f && rb != null)
                {
                    StartCoroutine(JitterVelocity(rb, 0.35f));
                }
            }

            // xen kẽ momen tập trung: ném 6 viên rất nhanh thành một cột
            if (Random.value < 0.2f)
            {
                for (int k = 0; k < 4; k++)
                {
                    GameObject b2 = Instantiate(darkShard, firePoint.position + new Vector3(0f, (k - 2) * 0.18f), Quaternion.identity);
                    Rigidbody2D rb2 = b2.GetComponent<Rigidbody2D>();
                    if (rb2) rb2.linearVelocity = (Vector2.left + Vector2.up * Random.Range(-0.05f, 0.05f)).normalized * bulletSpeed * 1.5f;
                }
            }

            yield return new WaitForSeconds(fireRate * Random.Range(0.95f, 1.05f));
        }
    }

    IEnumerator JitterVelocity(Rigidbody2D rb, float duration)
    {
        if (rb == null) yield break;
        float t = 0f;
        Vector2 baseVel = rb.linearVelocity;
        while (t < duration)
        {
            if (rb == null) yield break;
            Vector2 jitter = Rotate(baseVel.normalized, Random.Range(-10f, 10f)) * baseVel.magnitude * Random.Range(0.9f, 1.08f);
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, jitter, Time.deltaTime * 6f);
            t += Time.deltaTime;
            yield return null;
        }
    }

    // --------------------------------------------------------------------
    // 👁 Pattern 5: "Empty Souls" — nhiều hơn, bước chậm -> pause -> dash + chút homing / split cuối
    // --------------------------------------------------------------------
    IEnumerator Pattern5_EmptySouls()
    {
        int waveCount = 5;
        float delay = 0.6f;

        for (int i = 0; i < waveCount; i++)
        {
            int spawnCount = Random.Range(2, 4);
            for (int j = 0; j < spawnCount; j++)
            {
                Vector3 spawnOffset = new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(-1.5f, 1.5f));
                GameObject b = Instantiate(emptySoul, firePoint.position + spawnOffset, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb)
                {
                    rb.linearVelocity = Vector2.left * (bulletSpeed * 0.5f);
                    StartCoroutine(SoulBehavior(rb));
                }
            }

            // xen kẽ một luồng sát theo đường thẳng
            if (Random.value < 0.25f)
            {
                for (int k = 0; k < 1; k++)
                {
                    GameObject b2 = Instantiate(emptySoul, firePoint.position + new Vector3(0, (k*0.3f)-0.15f, 0), Quaternion.identity);
                    Rigidbody2D rb2 = b2.GetComponent<Rigidbody2D>();
                    if (rb2) rb2.linearVelocity = (Vector2.left + Vector2.up * Random.Range(-0.08f, 0.08f)).normalized * bulletSpeed * 1.12f;
                }
            }

            yield return new WaitForSeconds(delay * Random.Range(0.95f, 1.05f));
        }
    }

    IEnumerator SoulBehavior(Rigidbody2D rb)
    {
        if (rb == null) yield break;

        // pause thời gian chậm -> dash bất ngờ
        float pause = Random.Range(0.5f, 0.8f);
        rb.linearVelocity = Vector2.left * (bulletSpeed * 0.42f);
        yield return new WaitForSeconds(pause);

        // dash mạnh, có chút lệch y
        Vector2 dashDir = (Vector2.left + Vector2.up * Random.Range(-0.18f, 0.18f)).normalized;
        rb.linearVelocity = dashDir * (bulletSpeed * Random.Range(1.3f, 1.6f));

        // một chút homing trong khi dash để tăng khó
        GameObject pl = GameObject.FindGameObjectWithTag("Player");
        if (pl)
        {
            StartCoroutine(AdjustTrajectory(rb, pl.transform, 0.6f, 1.8f));
        }

        // cuối cùng một số soul sẽ nổ tách thành mảnh nhỏ
        if (Random.value < 0.18f)
        {
            yield return new WaitForSeconds(Random.Range(0.3f, 0.5f));
            // tách thành 2-3 shard nhỏ
            StartCoroutine(SplitAfterDelay(darkShard, rb.position, rb.linearVelocity.normalized, bulletSpeed * 0.85f, 0f, 2));
            // tiêu diệt bản thân nếu cần (để tránh chồng đống)
            if (rb != null && rb.gameObject != null) Destroy(rb.gameObject);
        }
    }
}
