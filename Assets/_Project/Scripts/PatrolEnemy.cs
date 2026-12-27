using System.Collections;
using UnityEngine;

public class PatrolEnemy : MonoBehaviour, IDamageable
{
    [Header("체력")]
    [SerializeField] private int maxHP = 5;

    [Header("연출")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float flashTime = 0.1f;

    [Header("순찰")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float patrolDistance = 3f;

    private int hp;
    private Color defaultColor;

    private Rigidbody2D rb;
    private float startX;
    private float direction = 1f;

    private void Awake()
    {
        hp = maxHP;
        defaultColor = spriteRenderer.color;

        rb = GetComponent<Rigidbody2D>();
        startX = transform.position.x;
    }

    private void FixedUpdate()
    {
        if (transform.position.x >= startX + patrolDistance)
        {
            direction = -1f;
        }
        else if (transform.position.x <= startX - patrolDistance)
        {
            direction = 1f;
        }

        rb.linearVelocity = new Vector2(direction * moveSpeed, 0f);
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
