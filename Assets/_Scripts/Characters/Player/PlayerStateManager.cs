using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateManager : MonoBehaviour
{
    public PlayerMovement movement;
    public PlayerStamina stamina;
    public PlayerBreath breath; // [THÊM MỚI]

    private PlayerInput playerInput;
    private InputAction holdBreathAction;
    private PlayerBaseState currentState;

    private PlayerWalkState walkState = new PlayerWalkState();
    private PlayerIdleState idleState = new PlayerIdleState();
    private PlayerRunState runState = new PlayerRunState();
    private PlayerDeadState deadState = new PlayerDeadState(); // [THÊM MỚI]

    private float lastTapTime;
    [SerializeField] private float doubleTapThreshold = 0.25f;

    private Vector2 lastTapDirection;
    public Vector2 MoveInput { get; set; }
    public bool IsRunning { get; private set; }
    public PlayerBaseState WalkState => walkState;
    public PlayerBaseState IdleState => idleState;
    public PlayerRunState RunState { get => runState; set => runState = value; }
    public PlayerBaseState DeadState => deadState; // [THÊM MỚI]

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        stamina = GetComponent<PlayerStamina>();
        breath = GetComponent<PlayerBreath>(); // [THÊM MỚI]
        playerInput = GetComponent<PlayerInput>();

        if (playerInput != null && playerInput.actions != null)
        {
            holdBreathAction = playerInput.actions.FindAction("HoldBreath", false);
        }
    }

    // [THÊM MỚI] Đăng ký lắng nghe sự kiện chết từ PlayerBreath
    private void OnEnable()
    {
        if (breath != null)
        {
            breath.OnSuffocated += HandleSuffocated;
        }
    }

    private void OnDisable()
    {
        if (breath != null)
        {
            breath.OnSuffocated -= HandleSuffocated;
        }
    }

    void Start()
    {
        currentState = idleState;
        currentState.EnterState(this);
    }

    void Update()
    {
        if (breath != null)
        {
            bool isHolding = currentState != deadState && holdBreathAction != null && holdBreathAction.IsPressed();
            breath.SetHoldingBreath(isHolding);
        }

        currentState.UpdateState(this);
    }

    void FixedUpdate()
    {
        currentState.FixedUpdateState(this);
    }

    public void SwitchState(PlayerBaseState state)
    {
        // [SỬA] Đã chết thì khóa cứng, không cho chuyển sang state nào khác
        if (currentState == deadState || currentState == state) return;

        currentState.ExitState(this);

        currentState = state;

        currentState.EnterState(this);
    }

    public void StopRunning()
    {
        IsRunning = false;
    }

    // [THÊM MỚI] Hàm xử lý khi hết 30s nín thở (không dùng lambda)
    private void HandleSuffocated()
    {
        SwitchState(deadState);
    }

    public void OnMove(InputValue value)
    {
        // [THÊM MỚI] Chặn di chuyển nếu đã chết
        if (currentState == deadState)
        {
            MoveInput = Vector2.zero;
            IsRunning = false;
            return;
        }

        Vector2 input = value.Get<Vector2>();

        // Phát hiện lần nhấn mới
        if (input != Vector2.zero && MoveInput == Vector2.zero)
        {
            float currentTime = Time.time;

            if (currentTime - lastTapTime <= doubleTapThreshold &&
                Vector2.Dot(input.normalized, lastTapDirection.normalized) > 0.9f)
            {
                IsRunning = true;
                lastTapTime = -1f;
                lastTapDirection = Vector2.zero;
            }
            else
            {
                IsRunning = false;
                lastTapTime = currentTime;
                lastTapDirection = input;
            }
        }

        // Khi thả phím thì ngừng chạy
        if (input == Vector2.zero)
        {
            IsRunning = false;
        }

        MoveInput = input;
    }
}