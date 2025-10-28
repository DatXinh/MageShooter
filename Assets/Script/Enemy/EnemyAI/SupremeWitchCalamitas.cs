using UnityEngine;
using System.Collections;

public class SupremeWitchCalamitas : MonoBehaviour
{
    public Transform firePoint;
    public GameObject BrimstoneBlast;
    public GameObject BrimstoneGigaBlast;
    public GameObject BrimstoneHellSkull;
    public GameObject GiantLostSoul;
    public GameObject SmallLostSoul;
    public GameObject GildedLostSoul;
    public GameObject VengeanceSkull;
    public GameObject VengefulArrow;

    public float globalSpeedMul = 1.15f; // nhân tốc độ viên đạn
    public float basePatternDelay = 1.2f; // thời gian giữa các pattern
    [Range(0f,1f)] public float overdriveChance = 0.18f; // xác suất overdrive

    private int currentPattern = 0;
    private bool isAttacking = false;

    void Start()
    {
        StartCoroutine(PatternLoop());
    }

    // Vòng lặp chọn pattern liên tục
    IEnumerator PatternLoop()
    {
        while (true)
        {
            if (!isAttacking)
            {
                isAttacking = true;
                bool overdrive = Random.value < overdriveChance;

                switch (currentPattern)
                {
                    case 0: yield return StartCoroutine(Pattern1_BrimstoneBurst(overdrive)); break;
                    case 1: yield return StartCoroutine(Pattern2_GigaFlame(overdrive)); break;
                    case 2: yield return StartCoroutine(Pattern3_HellSkullSpiral()); break;
                    case 3: yield return StartCoroutine(Pattern4_Soulstorm(overdrive)); break;
                    case 4: yield return StartCoroutine(Pattern5_GildedPunishment()); break;
                    case 5: yield return StartCoroutine(Pattern6_ShatteredHatred(overdrive)); break;
                    case 6: yield return StartCoroutine(Pattern7_ArrowOfWrath(overdrive)); break;
                    case 7: yield return StartCoroutine(Pattern8_UltimateCalamity(overdrive)); break;
                }
                currentPattern = (currentPattern + 1) % 8;
                isAttacking = false;

                // ngẫu nhiên nhỏ để tránh quá đều
                yield return new WaitForSeconds(basePatternDelay * Random.Range(0.85f, 1.1f));
            }
            yield return null;
        }
    }

    // ----- Helpers / trợ giúp -----

    // Bắn 1 viên với góc và tốc độ nhất định
    void FireBullet(GameObject bulletPrefab, float angleDeg, float speed)
    {
        if (bulletPrefab == null || firePoint == null) return;
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Vector2 dir = AngleToVector(angleDeg);
        Rigidbody2D brb = bullet.GetComponent<Rigidbody2D>();
        if (brb != null) brb.linearVelocity = dir * speed * globalSpeedMul; // dùng linearVelocity
        // xoay sprite theo hướng bay
        bullet.transform.right = dir;
    }

    // Chuyển góc (degree) -> vector 2D
    Vector2 AngleToVector(float angle)
    {
        float rad = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }

    // Sau delay tách viên đạn thành nhiều mảnh
    IEnumerator SplitAfterDelay(GameObject prefab, Vector2 pos, Vector2 baseDir, float speed, float delay, int pieces)
    {
        yield return new WaitForSeconds(delay);
        for (int i = 0; i < pieces; i++)
        {
            float off = Mathf.Lerp(-12f, 12f, (pieces == 1) ? 0.5f : (i / (float)(pieces - 1)));
            Vector2 dir = Rotate(baseDir, off + Random.Range(-3f, 3f));
            GameObject b = Instantiate(prefab, pos, Quaternion.identity);
            Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = dir * speed * Random.Range(0.9f, 1.08f); // dùng linearVelocity
            if (b) b.transform.right = dir;
        }
    }

    // Điều chỉnh quỹ đạo (nhỏ) để viên đạn dò mục tiêu trong thời gian duration
    IEnumerator AdjustTrajectory(Rigidbody2D rb, Transform target, float duration, float turnSpeed)
    {
        if (rb == null || target == null) yield break;
        float t = 0f;
        while (t < duration && rb != null)
        {
            Vector2 cur = rb.linearVelocity;
            if (cur.sqrMagnitude < 0.01f) yield break;
            Vector2 desired = ((Vector2)target.position - (Vector2)rb.position).normalized;
            Vector2 newDir = Vector2.Lerp(cur.normalized, desired, Time.deltaTime * turnSpeed).normalized;
            rb.linearVelocity = newDir * cur.magnitude;
            t += Time.deltaTime;
            yield return null;
        }
    }

    // Làm jitter (rung lắc) velocity trong duration
    IEnumerator JitterVelocity(Rigidbody2D rb, float duration)
    {
        if (rb == null) yield break;
        float t = 0f;
        Vector2 baseVel = rb.linearVelocity;
        while (t < duration)
        {
            if (rb == null) yield break;
            Vector2 jitter = Rotate(baseVel.normalized, Random.Range(-14f, 14f)) * baseVel.magnitude * Random.Range(0.88f, 1.12f);
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, jitter, Time.deltaTime * 8f);
            t += Time.deltaTime;
            yield return null;
        }
    }

    // Xoay vector theo deg độ
    Vector2 Rotate(Vector2 v, float deg)
    {
        float rad = deg * Mathf.Deg2Rad;
        float ca = Mathf.Cos(rad), sa = Mathf.Sin(rad);
        return new Vector2(v.x * ca - v.y * sa, v.x * sa + v.y * ca);
    }

    // ----- Patterns (tấn công) -----

    // Pattern 1: Brimstone burst (đợt dày, có split + homing)
    // Tốc độ giảm (dễ né hơn), vẫn giữ split/homing tỉ lệ
    IEnumerator Pattern1_BrimstoneBurst(bool overdrive)
    {
        float duration = overdrive ? 5f : 3.8f;
        float timer = 0f;
        float cadence = overdrive ? 0.12f : 0.18f;
        while (timer < duration)
        {
            // giảm một nửa lượng đạn: trước Random.Range(3,6) -> giờ Random.Range(1,3)
            int cluster = Random.Range(1, 3); // 1-2 viên mỗi cụm
            float center = Random.Range(160f, 200f);
            for (int i = 0; i < cluster; i++)
            {
                float a = center + Random.Range(-10f, 10f);
                GameObject b = Instantiate(BrimstoneBlast, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector2 dir = AngleToVector(a);
                    // giảm tốc độ từ 10f -> 7f
                    rb.linearVelocity = dir * (7f * Random.Range(0.95f, 1.15f) * globalSpeedMul); // dùng linearVelocity
                    b.transform.right = dir;
                    if (Random.value < 0.18f)
                    {
                        // homing nhẹ
                        GameObject pl = GameObject.FindGameObjectWithTag("Player");
                        if (pl) StartCoroutine(AdjustTrajectory(rb, pl.transform, 0.9f, Random.Range(1.8f, 3.0f)));
                    }
                    if (Random.value < 0.25f)
                    {
                        // split thành 2 sau delay nhỏ, split dùng tốc độ giảm (6f)
                        StartCoroutine(SplitAfterDelay(BrimstoneBlast, (Vector2)firePoint.position, dir, 6f, 0.36f, 2));
                    }
                }
            }
            timer += cadence;
            yield return new WaitForSeconds(cadence);
        }
    }

    // Pattern 2: Giga flame — nón về trái, nhanh hơn khi overdrive
    // Tốc độ chính giảm (16f->12f), focused luồng giảm (18f->14f)
    IEnumerator Pattern2_GigaFlame(bool overdrive)
    {
        int repeats = overdrive ? 9 : 6;
        float wait = overdrive ? 0.72f : 1f;
        for (int i = 0; i < repeats; i++)
        {
            int shots = 7;
            float center = 180f;
            float spread = 26f;
            for (int s = 0; s < shots; s++)
            {
                float angle = center + Mathf.Lerp(-spread, spread, s / (float)(shots - 1)) + Random.Range(-4f, 4f);
                GameObject b = Instantiate(BrimstoneGigaBlast, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector2 dir = AngleToVector(angle);
                    // giảm tốc độ
                    rb.linearVelocity = dir * (12f * Random.Range(0.95f, 1.12f) * globalSpeedMul); // dùng linearVelocity
                    b.transform.right = dir;
                }
            }

            // luồng tập trung thỉnh thoảng (giảm tốc)
            if (Random.value < 0.28f)
            {
                for (int k = 0; k < 3; k++)
                {
                    GameObject p = Instantiate(BrimstoneGigaBlast, firePoint.position, Quaternion.identity);
                    Rigidbody2D rbp = p.GetComponent<Rigidbody2D>();
                    if (rbp != null)
                    {
                        Vector2 dir = AngleToVector(180f + Random.Range(-3f, 3f));
                        rbp.linearVelocity = dir * (14f * globalSpeedMul); // dùng linearVelocity, giảm từ 18f->14f
                        p.transform.right = dir;
                        StartCoroutine(JitterVelocity(rbp, 0.45f));
                    }
                }
            }

            yield return new WaitForSeconds(wait * Random.Range(0.9f, 1.06f));
        }
    }

    // Pattern 3: Hell skull spiral (tăng lượng đạn & số vòng)
    IEnumerator Pattern3_HellSkullSpiral()
    {
        // tăng bullets per ring và rings
        int count = 18;       // tăng từ 12 -> 18
        float spin = 0f;
        int rings = 4;        // tăng từ 2 -> 4
        for (int r = 0; r < rings; r++)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (360f / count) * i + spin + Random.Range(-3f,3f);
                // Hell skull bay nhanh hơn 1 chút để khó né
                FireBullet(BrimstoneHellSkull, angle, 6.5f);
            }
            spin += 25f;
            // rút ngắn thời gian giữa vòng để áp lực lớn hơn
            yield return new WaitForSeconds(0.6f);
        }
        // thêm 1 lượt phụ nhỏ sau vòng lớn
        for (int i = 0; i < count / 2; i++)
        {
            FireBullet(BrimstoneHellSkull, Random.Range(0f,360f), 5.5f);
        }
        yield return new WaitForSeconds(0.9f);
    }

    // Pattern 4: Soulstorm — mũi đạn cung trái, có jitter và split
    IEnumerator Pattern4_Soulstorm(bool overdrive)
    {
        int rounds = overdrive ? 3 : 2;
        for (int r = 0; r < rounds; r++)
        {
            int count = overdrive ? 14 : 10;
            for (int i = 0; i < count; i++)
            {
                float angle = Random.Range(150f, 210f);
                GameObject b = Instantiate(SmallLostSoul, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector2 dir = AngleToVector(angle);
                    rb.linearVelocity = dir * (8f * Random.Range(0.9f, 1.12f) * globalSpeedMul);
                    b.transform.right = dir;
                    if (Random.value < 0.16f)
                        StartCoroutine(JitterVelocity(rb, 0.6f));
                    if (Random.value < 0.18f)
                        StartCoroutine(SplitAfterDelay(SmallLostSoul, (Vector2)firePoint.position, dir, 6.5f, 0.45f, 2));
                }
            }
            yield return new WaitForSeconds(0.8f);
        }

        // Đòn lớn cuối mỗi lượt
        for (int i = 0; i < 3; i++)
        {
            FireBullet(GiantLostSoul, 180f + Random.Range(-8f, 8f), 7.5f);
            yield return new WaitForSeconds(0.32f);
        }
        yield return new WaitForSeconds(1.1f);
    }

    // Pattern 5: Gilded punishment — tăng mật độ & số vòng
    IEnumerator Pattern5_GildedPunishment()
    {
        // tăng count và lặp 2 vòng
        int count = 16; // tăng từ 10 -> 16
        for (int pass = 0; pass < 2; pass++)
        {
            float offset = pass * 9f;
            for (int i = 0; i < count; i++)
            {
                float angle = i * (360f / count) + Random.Range(-2f, 2f) + offset;
                // sử dụng tốc độ hơi khác nhau để tạo lớp chồng chéo
                FireBullet(GildedLostSoul, angle, 5f + (pass * 0.6f));
            }
            yield return new WaitForSeconds(0.6f);
        }
        yield return new WaitForSeconds(1.6f);
    }

    // Pattern 6: Shattered hatred — burst nhanh hướng trái; có homing nhỏ
    IEnumerator Pattern6_ShatteredHatred(bool overdrive)
    {
        int loops = overdrive ? 22 : 16;
        float wait = overdrive ? 0.10f : 0.15f;
        for (int i = 0; i < loops; i++)
        {
            float angle = Random.Range(150f, 210f);
            GameObject b = Instantiate(VengeanceSkull, firePoint.position, Quaternion.identity);
            Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 dir = AngleToVector(angle);
                rb.linearVelocity = dir * (9f * Random.Range(0.95f, 1.12f) * globalSpeedMul);
                b.transform.right = dir;
                if (Random.value < 0.14f)
                {
                    GameObject pl = GameObject.FindGameObjectWithTag("Player");
                    if (pl) StartCoroutine(AdjustTrajectory(rb, pl.transform, 0.9f, 2.4f));
                }
            }
            yield return new WaitForSeconds(wait);
        }
    }

    // Pattern 7: Arrow of wrath — màn che sang trái, có burst ở giữa
    IEnumerator Pattern7_ArrowOfWrath(bool overdrive)
    {
        int rows = overdrive ? 3 : 2;
        for (int r = 0; r < rows; r++)
        {
            for (int i = -6; i <= 6; i++)
            {
                float angle = 180f + i * 8f + Random.Range(-2f, 2f);
                GameObject b = Instantiate(VengefulArrow, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector2 dir = AngleToVector(angle);
                    rb.linearVelocity = dir * (11f * (1f + Mathf.Abs(i) * 0.01f) * globalSpeedMul);
                    b.transform.right = dir;
                }
                yield return new WaitForSeconds(0.06f);
            }
            yield return new WaitForSeconds(0.28f);
        }

        // burst mạnh ở giữa đôi khi
        if (Random.value < 0.35f)
        {
            for (int k = 0; k < 5; k++)
            {
                FireBullet(VengefulArrow, 180f + Random.Range(-3f, 3f), 14f);
            }
        }
    }

    // Pattern 8: Ultimate calamity — nhiều đợt tấn công trái, dữ dội khi overdrive
    // Cập nhật: tăng số waveSets và đòn kết thúc bắn tất cả prefab nhiều lần
    IEnumerator Pattern8_UltimateCalamity(bool overdrive)
    {
        int waveSets = overdrive ? 5 : 4; // tăng khi overdrive
        for (int w = 0; w < waveSets; w++)
        {
            // brimstones arc
            for (int i = 0; i < 4 + (overdrive ? 2 : 0); i++)
                FireBullet(BrimstoneBlast, Random.Range(155f, 205f), 10f);

            // vengeance spikes
            for (int i = 0; i < 5 + (overdrive ? 3 : 1); i++)
                FireBullet(VengeanceSkull, Random.Range(150f, 210f), 8.5f);

            // fast giga shots
            for (int i = 0; i < 3; i++)
                FireBullet(BrimstoneGigaBlast, 180f + Random.Range(-10f, 10f), 13f);

            yield return new WaitForSeconds(0.9f);
        }

        // Đòn kết thúc mở rộng: dùng tất cả prefab, bắn nhiều viên mỗi loại
        GameObject[] allPrefabs = new GameObject[] {
            BrimstoneBlast, BrimstoneGigaBlast, BrimstoneHellSkull,
            GiantLostSoul, SmallLostSoul, GildedLostSoul,
            VengeanceSkull, VengefulArrow
        };

        // cho mỗi prefab bắn 3-5 viên ở góc ngẫu nhiên trong cung trái/360 (tùy loại)
        for (int p = 0; p < allPrefabs.Length; p++)
        {
            GameObject prefab = allPrefabs[p];
            if (prefab == null) continue;
            int shots = Random.Range(3, 6);
            for (int s = 0; s < shots; s++)
            {
                // với các loại vòng (HellSkull, Gilded) cho góc toàn vòng, còn lại chủ yếu hướng trái
                float angle;
                if (prefab == BrimstoneHellSkull || prefab == GildedLostSoul)
                    angle = Random.Range(0f, 360f);
                else
                    angle = Random.Range(150f, 210f);

                // tốc độ theo loại (một phạm vi để cảm giác đa dạng)
                float speed = Random.Range(6.5f, 14f);
                FireBullet(prefab, angle, speed);
            }
            // nhỏ giãn giữa loại để tạo màn hoà âm
            yield return new WaitForSeconds(0.18f);
        }

        // thêm 2 đợt nặng cuối cùng: bắn một lớp lớn hướng trái để kết thúc
        for (int i = 0; i < 10; i++)
        {
            FireBullet(BrimstoneBlast, Random.Range(155f, 205f), 9f);
            FireBullet(VengeanceSkull, Random.Range(150f, 210f), 9.5f);
        }

        yield return new WaitForSeconds(1.6f);
    }
}