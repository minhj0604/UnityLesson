using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("체력")]
    [SerializeField] private int maxHP = 5;
    [SerializeField] private float hitInvincibleTime = 0.5f;

    [Header("연출")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color invincibleColor = new Color(1f, 1f, 1f, 0.5f);
    [SerializeField] private float flashTime = 0.1f;

    private Color defaultColor;
    private bool isHitInvincible;

    public int Hp { get; private set; }
    public bool IsInvincible { get; private set; }

    private void Awake()
    {
        Hp = maxHP;
        defaultColor = spriteRenderer.color;
        isHitInvincible = false;
    }

    public void SetInvincible(bool isOn)
    {
        IsInvincible = isOn;
        spriteRenderer.color = isOn ? invincibleColor : defaultColor;
    }

    public void TakeDamage(int damage)
    {
        if (isHitInvincible || IsInvincible) return;
        if (Hp <= 0) return;
       
        Hp -= damage;
        Debug.Log($"플레이어 맞음: -{damage}, 남은 HP {Hp}");

        if (Hp <= 0)
        {
            Hp = 0;
            Debug.Log("플레이어 사망");
        }

        StartCoroutine(HitInvincibleRoutine());
    }

    private IEnumerator HitInvincibleRoutine()
    {
        isHitInvincible = true;
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(flashTime);
        spriteRenderer.color = IsInvincible ? invincibleColor : defaultColor;

        yield return new WaitForSeconds(hitInvincibleTime);

        isHitInvincible = false;
    }
}
