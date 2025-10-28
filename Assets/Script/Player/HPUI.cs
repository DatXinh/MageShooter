using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HPUI : MonoBehaviour
{
    public GameObject healthIconPrefab;
    public Sprite fullHealthSprite;
    public Sprite emptyHealthSprite;

    private List<Image> healthIcons = new List<Image>();
    public PlayerHP playerHP;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHP = FindFirstObjectByType<PlayerHP>();
        CreateHealthIcons();
        UpdateHealthUI();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void CreateHealthIcons()
    {
        for (int i = 0; i < playerHP.maxHP; i++)
        {
            GameObject icon = Instantiate(healthIconPrefab, transform);
            Image img = icon.GetComponent<Image>();
            healthIcons.Add(img);
        }
    }

    public void UpdateHealthUI()
    {
        int currentHealth = playerHP.currentHP;

        for (int i = 0; i < healthIcons.Count; i++)
        {
            if (i < currentHealth)
                healthIcons[i].sprite = fullHealthSprite;
            else
                healthIcons[i].sprite = emptyHealthSprite;
        }
    }
}
