using System;
using UnityEngine;

public class Knight : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private Transform feetPoint;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D knight;
    private Animator animator;

    public event EventHandler<OnCoinPickUpEventArgs> OnCoinPickUp;
    public class OnCoinPickUpEventArgs : EventArgs
    {
        public int coinValue;
        public OnCoinPickUpEventArgs(int coinValue)
        {
            this.coinValue = coinValue;
        }
    }
    private void Awake()
    {
        knight = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    private void FixedUpdate()
    {
        HandleMove();
        HandleSkill();
    }
    public enum State
    {
        Idle,
        Run,
        Roll,
        Hit,
        Death
    }
    private State state;
    private void FacingDirection(float direction)
    {
        if (direction > 0)
        {
            knight.transform.localScale = new Vector3(1, 1, 1);
        }
        else if (direction < 0)
        {
            knight.transform.localScale = new Vector3(-1, 1, 1);
        }
    }
    private void ChangeAnimator()
    {
        bool isIdle = true;
        bool isRunning = true;
        bool isRoll = true;
        switch (state)
        {
            case State.Idle:
                animator.SetBool(nameof(isIdle), state == State.Idle);
                animator.SetBool(nameof(isRunning), false);
                animator.SetBool(nameof(isRoll), false);

                break;
            case State.Run:
                animator.SetBool(nameof(isIdle), false);
                animator.SetBool(nameof(isRunning), state == State.Run);
                animator.SetBool(nameof(isRoll), false);

                break;
            case State.Roll:
                animator.SetBool(nameof(isRoll), state == State.Roll);
                animator.SetBool(nameof(isIdle), false);
                animator.SetBool(nameof(isRunning), false);
                break;
            case State.Hit:
                break;
            case State.Death:
                break;
        }
    }
    private void ChangeState(State newState)
    {
        if (state == newState)
            return;
        state = newState;
        ChangeAnimator();
    }
    private void HandleMove()
    {
        bool isMoveRightPressed = GameInput.Instance.IsMoveRightPressed();
        bool isMoveLeftPressed = GameInput.Instance.IsMoveLeftPressed();
        float direction = 0f;
        if (isMoveRightPressed && !isMoveLeftPressed)
        {
            direction = 1f;
        }
        else if (isMoveLeftPressed && !isMoveRightPressed)
        {
            direction = -1f;
        }
        FacingDirection(direction);
        knight.linearVelocity = new Vector2(direction * moveSpeed, knight.linearVelocity.y);
        ChangeState(direction == 0f ? State.Idle : State.Run);
    }

    private void HandleSkill()
    {
        bool isJumpPressed = GameInput.Instance.IsJumpPressed();
        bool isRollPressed = GameInput.Instance.IsRollPressed();
        if (isRollPressed && state != State.Roll)
        {
            ChangeState(State.Roll);
        }
        if (isJumpPressed && IsGrounded())
        {
            knight.linearVelocity =
                new Vector2(knight.linearVelocity.x, jumpForce);
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(
            feetPoint.position,
            checkRadius,
            groundLayer
        ) != null;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Coin>(out Coin coin))
        {
            coin.DestroyCoin();
            OnCoinPickUp?.Invoke(this, new OnCoinPickUpEventArgs(coin.GetCoinValue()));
        }
    }
}