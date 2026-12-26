using System.Collections;
using UnityEngine;

public class Scarecrow : MonoBehaviour, IDamageable
{
    [Header("체력")]
    [SerializeField] private int maxHP = 5;

    [Header("연출")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float flashTime = 0.1f;

    private int hp;
    private Color defaultColor;

    private void Awake()
    {
        hp = maxHP;
        defaultColor = spriteRenderer.color;
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
        StartCoroutine(FlashRoutine());
        Debug.Log($"{name} 맞음: -{damage}, 남은 HP {hp}");

        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log($"{name} 쓰러짐");
        Destroy(gameObject);
    }

    private IEnumerator FlashRoutine()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(flashTime);
        spriteRenderer.color = defaultColor;
    }

    [ContextMenu("테스트: 데미지 1")]
    private void TestDamage()
    {
        TakeDamage(1);
    }
}
