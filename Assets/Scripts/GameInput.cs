using UnityEngine;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }
    private InputActions inputActions;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        inputActions = new InputActions();
        inputActions.Enable();
    }

    public bool IsMoveRightPressed()
    {
        return inputActions.Knight.MoveRight.IsPressed();
    }
    public bool IsMoveLeftPressed()
    {
        return inputActions.Knight.MoveLeft.IsPressed();
    }
    public bool IsJumpPressed()
    {
        return inputActions.Knight.Jump.IsPressed();
    }
    public bool IsRollPressed()
    {
        return inputActions.Knight.Roll.IsPressed();
    }
}
