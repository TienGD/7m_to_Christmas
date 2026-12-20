using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateManager : MonoBehaviour
{
    public PlayerMovement movement;
    public PlayerStamina stamina;
    private PlayerBaseState currentState;

    private PlayerWalkState walkState = new PlayerWalkState();
    private PlayerIdleState idleState = new PlayerIdleState();

    private PlayerRunState runState = new PlayerRunState();

    private float lastTapTime;
    [SerializeField] private float doubleTapThreshold = 0.25f;

    private Vector2 lastTapDirection;
    public Vector2 MoveInput { get; set; }
    public bool IsRunning { get; private set; }
    public PlayerBaseState WalkState => walkState;
    public PlayerBaseState IdleState => idleState;
    public PlayerRunState RunState { get => runState; set => runState = value; }

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        stamina = GetComponent<PlayerStamina>();
    }

    void Start()
    {
        currentState = idleState;
        currentState.EnterState(this);
    }

    void Update()
    {
        currentState.UpdateState(this);
    }

    void FixedUpdate()
    {
        currentState.FixedUpdateState(this);
    }

    public void SwitchState(PlayerBaseState state)
    {
        if (currentState == state) return;

        currentState.ExitState(this);

        currentState = state;

        currentState.EnterState(this);
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        // Phát hiện lần nhấn mới
        if (input != Vector2.zero && MoveInput == Vector2.zero)
        {
            float currentTime = Time.time;

            if (currentTime - lastTapTime <= doubleTapThreshold &&
                Vector2.Dot(input.normalized, lastTapDirection.normalized) > 0.9f)
            {
                IsRunning = true;
            }
            else
            {
                IsRunning = false;
            }

            lastTapTime = currentTime;
            lastTapDirection = input;
        }

        // Khi thả phím thì ngừng chạy
        if (input == Vector2.zero)
        {
            IsRunning = false;
        }

        MoveInput = input;
    }
}