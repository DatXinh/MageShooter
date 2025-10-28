using UnityEngine;

public class ParallaxLooper : MonoBehaviour
{
    [Header("Parallax Settings")]
    public float baseSpeed = 2f;        // tốc độ layer đầu tiên
    public float speedDecay = 0.6f;     // mỗi layer sau chậm hơn
    public Vector2 direction = Vector2.down; // hướng cuộn
    public bool verticalLoop = true;    // true = cuộn dọc, false = cuộn ngang

    private Transform[] layers;
    private float[] layerSpeeds;
    private float[] spriteSize; // kích thước mỗi layer để loop chính xác

    void Start()
    {
        int count = transform.childCount;
        layers = new Transform[count];
        layerSpeeds = new float[count];
        spriteSize = new float[count];

        for (int i = 0; i < count; i++)
        {
            layers[i] = transform.GetChild(i);
            layerSpeeds[i] = baseSpeed * Mathf.Pow(speedDecay, (layers.Length - 1 - i));
            // Ước lượng kích thước từ sprite đầu tiên trong layer
            SpriteRenderer sr = layers[i].GetChild(0).GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                spriteSize[i] = verticalLoop ? sr.bounds.size.y : sr.bounds.size.x;
            }
        }
    }

    void Update()
    {
        for (int i = 0; i < layers.Length; i++)
        {
            float moveSpeed = layerSpeeds[i] * Time.deltaTime;
            Transform a = layers[i].GetChild(0);
            Transform b = layers[i].GetChild(1);

            // Di chuyển 2 sprite trong layer
            a.Translate(direction.normalized * moveSpeed, Space.World);
            b.Translate(direction.normalized * moveSpeed, Space.World);

            // Kiểm tra và loop
            if (verticalLoop)
            {
                if (direction.y < 0)
                {
                    if (a.position.y <= -spriteSize[i])
                        a.position = new Vector3(a.position.x, b.position.y + spriteSize[i], a.position.z);
                    else if (b.position.y <= -spriteSize[i])
                        b.position = new Vector3(b.position.x, a.position.y + spriteSize[i], b.position.z);
                }
                else
                {
                    if (a.position.y >= spriteSize[i])
                        a.position = new Vector3(a.position.x, b.position.y - spriteSize[i], a.position.z);
                    else if (b.position.y >= spriteSize[i])
                        b.position = new Vector3(b.position.x, a.position.y - spriteSize[i], b.position.z);
                }
            }
            else
            {
                if (direction.x < 0)
                {
                    if (a.position.x <= -spriteSize[i])
                        a.position = new Vector3(b.position.x + spriteSize[i], a.position.y, a.position.z);
                    else if (b.position.x <= -spriteSize[i])
                        b.position = new Vector3(a.position.x + spriteSize[i], b.position.y, b.position.z);
                }
                else
                {
                    if (a.position.x >= spriteSize[i])
                        a.position = new Vector3(b.position.x - spriteSize[i], a.position.y, a.position.z);
                    else if (b.position.x >= spriteSize[i])
                        b.position = new Vector3(a.position.x - spriteSize[i], b.position.y, b.position.z);
                }
            }
        }
    }
}
