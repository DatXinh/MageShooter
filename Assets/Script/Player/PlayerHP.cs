using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    public int maxHP = 10;
    public int currentHP;

    public FlashOnHit flashOnHit;

    public AudioSource hurtSound;

    public GameObject DeadPanel;

    public float invincibilityDuration = 1.0f; // Duration of invincibility in seconds
    private float invincibilityTimer = 0.0f;
    private bool isInvincible = false;

    void Awake()
    {
        currentHP = maxHP;
        DeadPanel.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (flashOnHit == null)
            flashOnHit = GetComponent<FlashOnHit>();
        if (hurtSound == null)
            hurtSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
            }
        }
    }
    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHP -= damage;
        flashOnHit.Flash();
        if (hurtSound != null)
            hurtSound.Play();
        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
        else
        {
            isInvincible = true;
            invincibilityTimer = invincibilityDuration;
        }
    }
    public bool Invincible()
    {
        return isInvincible;
    }
    private void Die()
    {
        // Hiển thị panel chết
        if (DeadPanel != null)
            DeadPanel.SetActive(true);
        // Tạm dừng trò chơi
        Time.timeScale = 0f;
    }
}
