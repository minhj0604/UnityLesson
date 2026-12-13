using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

// 금요일(11/27)까지 완성한 PlayerController
// = 2회차 완성 코드(이동ㆍ점프ㆍ코요테ㆍ점프 버퍼ㆍFlip) + 미션 1(구르기 첫 버전)
// [미션 1]이라고 적힌 곳이 금요일에 추가한 부분
public class PlayerController : MonoBehaviour
{
    public enum PlayerState
    {
        None = -1,
        Idle,
        Run,
        Jump,
        Fall,
        Roll,
    }

    [Header("입력")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference rollAction;      // [미션 1] Inspector에서 Player/Roll 연결

    [Header("이동")]
    [SerializeField] private float moveSpeed = 8f;

    [Header("점프")]
    [SerializeField] private float jumpForce = 14f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    [Header("구르기")]                                              // [미션 1]
    [SerializeField] private float rollSpeed = 16f;
    [SerializeField] private float rollDuration = 0.25f;

    [Header("바닥 체크")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.8f, 0.1f);
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private float coyoteTimer;
    private float jumpBufferTimer;

    private float rollTimer;       // [미션 1] 구르기 남은 시간
    private float rollDirection;   // [미션 1] 1이면 오른쪽, -1이면 왼쪽

    public bool IsGrounded { get; private set; }
    public bool IsFacingRight { get; private set; } = true;
    public PlayerState CurrentState { get; private set; } = PlayerState.Idle;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
        rollAction.action.Enable();   // [미션 1]
    }

    private void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>().x;

        // 바닥 체크 + 코요테 타이머
        IsGrounded = CheckGround();
        if (IsGrounded)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        // 점프 버퍼 타이머
        if (jumpAction.action.WasPressedThisFrame())
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        switch (CurrentState) 
        {
            case PlayerState.Roll:
                rollTimer -= Time.deltaTime;
                if (rollTimer <= 0f) ChangeState(PlayerState.Idle);
                break;
            default:
                if (rollAction.action.WasPressedThisFrame())
                {
                    StartRoll();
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
        // [미션 1] 구르는 중이면 구르기 속도, 아니면 원래대로 방향키 속도
        switch (CurrentState)
        {
            case PlayerState.Roll:
                rb.linearVelocity = new Vector2(rollDirection * rollSpeed, 0f);
                break;
            default:
                rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
                break;
        }

        //if (CurrentState == PlayerState.Roll)
        //    rb.linearVelocity = new Vector2(rollDirection * rollSpeed, 0f);
        //else
        //    rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void ChangeState(PlayerState newState)
    {
        if (CurrentState == newState)
        {
            return;
        }
        CurrentState = newState;
    }

    private void UpdateMoveState()
    {
        if (IsGrounded && rb.linearVelocity.y <= 0.1f)
        {
            ChangeState(moveInput == 0 ? PlayerState.Idle : PlayerState.Run);
        }
        else
        {
            ChangeState(PlayerState.Jump);
        }
    }

    private void StartRoll()
    {
        ChangeState(PlayerState.Roll);
        rollTimer = rollDuration;
        rollDirection = IsFacingRight ? 1f : -1f;
    }

    private void HandleJump()
    {
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            Jump();
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }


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