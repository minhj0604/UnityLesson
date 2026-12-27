using UnityEngine;
using System.Collections;

public abstract class Enemy : MonoBehaviour, IDamageable
{
    [Header("체력")]
    [SerializeField] protected int maxHP = 5;

    [Header("연출")]
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] private float flashTime = 0.1f;

    [Header("공격")]
    [SerializeField] private int contactDamage = 1;

    protected int hp;
    private Color defaultColor;

    protected virtual void Awake()
    {
        hp = maxHP;
        defaultColor = spriteRenderer.color;
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (contactDamage <= 0)
        {
            return;
        }
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (other.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(contactDamage);
        }
    }

    protected abstract void Move();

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

    protected virtual void Die()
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
