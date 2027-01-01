using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("체력")]
    [SerializeField] private int maxHP = 5;
    [SerializeField] private float hitInvincibleTime = 0.5f;

    [Header("연출")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color invincibleColor = new Color(1f, 1f, 1f, 0.5f);

    private Color defaultColor;

    public int Hp { get; private set; }
    public bool IsInvincible { get; private set; }

    private void Awake()
    {
        defaultColor = spriteRenderer.color;
    }

    public void SetInvincible(bool isOn)
    {
        IsInvincible = isOn;
        spriteRenderer.color = isOn ? invincibleColor : defaultColor;
    }
}
