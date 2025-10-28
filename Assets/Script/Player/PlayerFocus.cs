using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFocus : MonoBehaviour
{
    public SpriteRenderer hurtBox;       // tham chiếu đến object hurtbox con
    public float normalSpeed;   // tốc độ bình thường
    public float focusSpeed;    // tốc độ khi giữ shift

    private PlayerController playerController; // nếu bạn có script di chuyển riêng
    private bool isFocusHeld = false; // trạng thái giữ focus
    private InputSystem_Actions inputActions;

    void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
        inputActions = new InputSystem_Actions();
        normalSpeed = playerController.moveSpeed;
        focusSpeed = normalSpeed * 0.75f; // giảm tốc độ khi focus
    }
    void Start()
    {
        hurtBox.enabled = false; // ẩn hurt box lúc đầu
    }

    void Update()
    {
        if (isFocusHeld)
        {
            hurtBox.enabled = true; // hiện hurt box khi giữ focus
            playerController.moveSpeed = focusSpeed; // giảm tốc độ di chuyển
        }
        else
        {
            hurtBox.enabled = false; // ẩn hurt box khi không giữ focus
            playerController.moveSpeed = normalSpeed; // tốc độ bình thường
        }
    }
    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Focus.performed += ctx => isFocusHeld = true;
        inputActions.Player.Focus.canceled += ctx => isFocusHeld = false;
    }
    private void OnDisable()
    {
        inputActions.Disable();
    }
}
