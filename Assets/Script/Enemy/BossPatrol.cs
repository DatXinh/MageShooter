using UnityEngine;

public class BossPatrol : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float arriveThreshold = 0.2f; // khoảng cách coi như đã tới target
    public float waitTime = 1f;          // thời gian chờ mỗi lần đến nơi
    public Vector2 areaSize = new Vector2(16f, 8f);
    public float enterDuration = 2f; // thời gian đi vào màn hình trước khi random move

    private Rigidbody2D rb;
    private Vector2 centerPoint;
    private Vector2 minBounds;
    private Vector2 maxBounds;

    private Vector2 targetPos;
    private bool isEntering = true;
    private float enterTimer;
    private float waitTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        // lấy vị trí spawn làm center
        centerPoint = transform.position;
        minBounds = centerPoint - areaSize / 2f;
        maxBounds = centerPoint + areaSize / 2f;

        enterTimer = enterDuration;
        isEntering = true;
        PickNewTarget();
    }

    private void FixedUpdate()
    {
        if (isEntering)
            EnterScreen();
        else
            RandomMove();
    }

    private void EnterScreen()
    {
        // Boss đi thẳng vào giữa vùng
        Vector2 target = centerPoint;
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * moveSpeed;

        enterTimer -= Time.fixedDeltaTime;
        if (enterTimer <= 0f || Vector2.Distance(transform.position, target) < 0.2f)
        {
            isEntering = false;
            waitTimer = 0f;
            PickNewTarget();
        }
    }

    private void RandomMove()
    {
        if (waitTimer > 0f)
        {
            rb.linearVelocity = Vector2.zero;
            waitTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector2 dir = (targetPos - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * moveSpeed;

        if (Vector2.Distance(transform.position, targetPos) < arriveThreshold)
        {
            waitTimer = waitTime;
            PickNewTarget();
        }
    }

    private void PickNewTarget()
    {
        float x = Random.Range(minBounds.x, maxBounds.x);
        float y = Random.Range(minBounds.y, maxBounds.y);
        targetPos = new Vector2(x, y);
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 drawCenter = Application.isPlaying ? centerPoint : (Vector2)transform.position;
        Gizmos.color = Application.isPlaying ? Color.green : Color.red;
        Gizmos.DrawWireCube(drawCenter, areaSize);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(targetPos, 0.2f);
        }
    }
    public void StopMovement()
    {
        rb.bodyType = RigidbodyType2D.Static;
    }
}
