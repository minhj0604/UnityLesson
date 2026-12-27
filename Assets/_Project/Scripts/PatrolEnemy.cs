using System.Collections;
using UnityEngine;

public class PatrolEnemy : Enemy
{
    [Header("¼øÂû")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float patrolDistance = 3f;

    private Rigidbody2D rb;
    private float startX;
    private float direction = 1f;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        startX = transform.position.x;
    }

    protected override void Move()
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
}
