using UnityEngine;

public class SineBullet : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private float amplitude;
    private float frequency;
    private float timeAlive;

    public void Init(Vector2 dir, float spd, float amp, float freq)
    {
        direction = dir.normalized;
        speed = spd;
        amplitude = amp;
        frequency = freq;
    }

    void Update()
    {
        timeAlive += Time.deltaTime;

        // Dịch chuyển theo sin vuông góc với hướng bay chính
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);
        Vector2 offset = perpendicular * Mathf.Sin(timeAlive * frequency) * amplitude;

        transform.position += (Vector3)(direction * speed * Time.deltaTime + offset * Time.deltaTime);
    }
}
