using UnityEngine;
using System.Collections;

public class EnemyHP : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public FlashOnHit flashOnHit;

    public GameObject DeadEffect;
    public GameObject DeadPanel;
    public MonoBehaviour[] componentsToDisable;

    public SpriteRenderer spriteRenderer;
    public BossPatrol bossPatrol;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (bossPatrol == null)
            bossPatrol = GetComponent<BossPatrol>();
        if (DeadEffect != null) DeadEffect.SetActive(false);
        if (DeadPanel != null) DeadPanel.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (flashOnHit == null)
            flashOnHit = GetComponent<FlashOnHit>();
    }

    // Update is called once per frame
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (flashOnHit != null) flashOnHit.Flash();
        if (currentHealth <= 0)
        {
            isDead = true;
            if (bossPatrol != null) bossPatrol.StopMovement();
            StartCoroutine(HandleDeath());
        }
    }

    private IEnumerator HandleDeath()
    {
        foreach (MonoBehaviour component in componentsToDisable)
        {
            if(component != this)
            {
                component.StopAllCoroutines();
            }
        }
        // Disable specified components
        foreach (var component in componentsToDisable)
        {
            component.enabled = false;
        }
        // Pause game for 1 real-time seconds
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.2f);
        // Resume game
        Time.timeScale = 1f;
        // Show dead effect for 2 seconds
        if (DeadEffect != null) DeadEffect.SetActive(true);
        yield return new WaitForSeconds(3f);
        // Disable sprite renderers on this object and children
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        // Turn off dead effect and show dead panel
        if (DeadEffect != null) DeadEffect.SetActive(false);
        if (DeadPanel != null) DeadPanel.SetActive(true);
        Time.timeScale = 0f; // Pause game indefinitely
    }
}
