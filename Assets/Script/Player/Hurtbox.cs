using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    public PlayerHP playerHP;
    public HPUI hpUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHP = GetComponentInParent<PlayerHP>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void hurtPlayer(int damage)
    {
        if (playerHP != null)
        {
            playerHP.TakeDamage(damage);
            hpUI.UpdateHealthUI();
        }
    }
}
