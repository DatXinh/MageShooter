using UnityEngine;
using System.Collections;
using DG.Tweening;

public class FlashOnHit : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Material flashMaterial; // material trắng hoặc sáng
    public float flashTime = 0.1f;

    private Material originalMaterial;
    private float flashTimer;
    private bool isFlashing;

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        originalMaterial = spriteRenderer.material;
    }

    public void Flash()
    {
        spriteRenderer.material = flashMaterial;
        spriteRenderer.DOFade(0.6f, flashTime * 0.5f).From(1f).OnComplete(() =>
        {
            spriteRenderer.material = originalMaterial;
            spriteRenderer.color = Color.white;
        });
    }

    void Update()
    {
        if (isFlashing)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                spriteRenderer.material = originalMaterial;
                isFlashing = false;
            }
        }
    }
}
