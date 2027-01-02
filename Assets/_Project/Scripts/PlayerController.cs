using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// 플레이어 상태: 한 번에 하나만
public enum PlayerState { Idle, Run, Jump, Fall, Roll, Attack}

public class PlayerController : MonoBehaviour
{
    [Header("입력")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference rollAction;
    [SerializeField] private InputActionReference attackAction;

    [Header("이동")]
    [SerializeField] private float moveSpeed = 8f;

    [Header("점프")]
    [SerializeField] private float jumpForce = 14f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    [Header("구르기")]
    [SerializeField] private float rollSpeed = 16f;
    [SerializeField] private float rollDuration = 0.25f;
    [SerializeField] private float rollCooldown = 1f;

    [Header("공격")]
    [SerializeField] private Transform attackPoint;          // 공격 판정 원의 중심 (자식 오브젝트)
    [SerializeField] private float attackRadius = 0.6f;      // 공격 판정 원의 반지름
    [SerializeField] private LayerMask enemyLayer;           // 이 레이어만 때림
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackDuration = 0.3f;    // 공격 한 번에 걸리는

    [Header("바닥 체크")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.8f, 0.1f);
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private PlayerHealth playerHealth;
    private float moveInput;
    private float coyoteTimer;
    private float jumpBufferTimer;

    private float rollDirection;   // 1이면 오른쪽, -1이면 왼쪽
    private float lastRollEndTime = -999;

    private bool canAirRoll;

    public bool IsGrounded { get; private set; }
    public bool IsFacingRight { get; private set; } = true;
    public PlayerState CurrentState { get; private set; } = PlayerState.Idle;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
        rollAction.action.Enable();
        attackAction.action.Enable();
    }

    private void Update()
    {
        // ----- 상태와 상관없이 항상 하는 것 -----
        moveInput = moveAction.action.ReadValue<Vector2>().x;

        // 바닥 체크 + 코요테 타이머
        IsGrounded = CheckGround();
        if (IsGrounded)
        {
            coyoteTimer = coyoteTime;
            canAirRoll = true;
        }
        else
            coyoteTimer -= Time.deltaTime;

        // 점프 버퍼 타이머
        if (jumpAction.action.WasPressedThisFrame())
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        // ----- 상태에 따라 다르게 하는 것 -----
        switch (CurrentState)
        {
            case PlayerState.Roll:
                // 구르는 중: 아무것도 안 함 (끝내는 건 RollRoutine이 함)
                break;
            case PlayerState.Attack:
                // 공격 중: 아무것도 안 함 (끝내는 건 AttackRoutine이 함)
                break;
            default:   // Idle, Run, Jump, Fall
                if (rollAction.action.WasPressedThisFrame() && Time.time >= lastRollEndTime + rollCooldown)
                {
                    StartCoroutine(RollRoutine());
                    break;   // 구르기를 시작했으면 아래 줄은 실행 안 하고 switch를 빠져나감
                }
                if (attackAction.action.WasPressedThisFrame())
                {
                    StartCoroutine(AttackRoutine());
                    break;
                }

                HandleJump();
                HandleFlip();
                UpdateMoveState();
                break;
        }
    }

    private void FixedUpdate()
    {
        switch (CurrentState)
        {
            case PlayerState.Roll:
                // 구르는 중: 구르기 속도로, y는 0
                rb.linearVelocity = new Vector2(rollDirection * rollSpeed, rb.linearVelocity.y);
                break;
            case PlayerState.Attack:
                rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
                break;
            default:   // Idle, Run, Jump, Fall
                // 원래대로 방향키 속도
                rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
                break;
        }
    }

    private void ChangeState(PlayerState newState)
    {
        if (CurrentState == newState) return;
        //Debug.Log($"상태 변경: {CurrentState} → {newState}");
        CurrentState = newState;
    }

    private void UpdateMoveState()
    {
        if (IsGrounded && rb.linearVelocity.y <= 0.01f)
            ChangeState(moveInput != 0f ? PlayerState.Run : PlayerState.Idle);
        else
            ChangeState(rb.linearVelocity.y > 0f ? PlayerState.Jump : PlayerState.Fall);
    }

    private IEnumerator RollRoutine()
    {
        // ----- 시작 -----
        ChangeState(PlayerState.Roll);
        if (moveInput != 0)
        {
            rollDirection = Mathf.Sign(moveInput);
        }
        else
        {
            rollDirection = IsFacingRight ? 1f : -1f;
        }
        if (!IsGrounded) canAirRoll = false;
        playerHealth.SetInvincible(true);

        if (rb.linearVelocity.y > 0)
        {
            rb.linearVelocityY = 0;
        }
        // ----- 유지: rollDuration 동안 한 프레임씩 기다림 -----
        float elapsed = 0f;
        while (elapsed < rollDuration)
        {
            elapsed += Time.deltaTime;
            yield return null;   // 다음 프레임까지 쉬었다가 여기서 이어서 실행
        }

        // ----- 끝 -----
        playerHealth.SetInvincible(false);
        lastRollEndTime = Time.time;
        ChangeState(IsGrounded ? PlayerState.Idle : PlayerState.Fall);
    }

    private IEnumerator AttackRoutine()
    {
        ChangeState(PlayerState.Attack);
        DoAttackHit();
        yield return new WaitForSeconds(attackDuration);
        ChangeState(IsGrounded ? PlayerState.Idle : PlayerState.Fall);
    }

    private void DoAttackHit()
    {
        if (attackDamage <= 0) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, enemyLayer);
        Debug.Log($"공격 범위 안: {hits.Length}개");

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(attackDamage);
            }
        }
    }

    private void HandleJump()
    {
        // 둘 다 남아 있으면 점프
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            Jump();
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        // 가변 점프
        if (jumpAction.action.WasReleasedThisFrame() && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }
    }

    private void HandleFlip()
    {
        if (moveInput > 0f) Flip(true);
        else if (moveInput < 0f) Flip(false);
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private bool CheckGround()
    {
        return Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer) != null;
    }

    private void Flip(bool faceRight)
    {
        if (faceRight == IsFacingRight) return;

        IsFacingRight = faceRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }

}