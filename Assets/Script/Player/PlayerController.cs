using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    private Vector2 moveInput;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform shootPoint;
    public float fireRate = 0.1f; // thời gian giữa các viên đạn
    private bool isShooting;
    private float fireCooldown;

    public GameObject pausePanel;

    private Rigidbody2D rb;
    private InputSystem_Actions inputActions;
    private bool isPaused; // added

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // khởi tạo input system
        inputActions = new InputSystem_Actions();
        pausePanel.SetActive(false);
        isPaused = false;
    }
    void Start()
    {
        fireCooldown = 0f;
    }
    private void OnEnable()
    {
        inputActions.Enable();

        // gán action
        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMove;

        inputActions.Player.Attack.performed += ctx => isShooting = true;
        inputActions.Player.Attack.canceled += ctx => isShooting = false;
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update()
    {
        // toggle pause bằng phím Esc (New Input System)
        if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        HandleShooting();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void Move()
    {
        Vector2 movement = moveInput.normalized * moveSpeed;

        rb.linearVelocity = movement; // bạn dùng linearVelocity thay vì velocity
    }

    private void HandleShooting()
    {
        if (isShooting)
        {
            if (fireCooldown <= 0f)
            {
                Shoot();
                fireCooldown = fireRate;
            }
        }

        if (fireCooldown > 0f)
            fireCooldown -= Time.deltaTime;
    }

    private void Shoot()
    {
        if (bulletPrefab != null && shootPoint != null)
        {
            Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }
}
