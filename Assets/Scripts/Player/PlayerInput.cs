using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public UnityEngine.InputSystem.PlayerInput manager;

    public bool canMove;
    public bool canJump;
    public bool canAttack;

    public float Horizontal
    {
        get; private set;
    }
    public bool JumpPass
    {
        get; set;
    }
    public bool Beats
    {
        get; set;
    }
    private void Awake ()
    {
        manager = GetComponent<UnityEngine.InputSystem.PlayerInput>();
    }
    public void OnMove (InputValue value)
    {
        if (canMove)
            Horizontal = value.Get<Vector2>().x;
    }

    public void OnJump (InputValue value)
    {
        if (canJump)
            JumpPass = value.isPressed;
    }

    public void OnAttack (InputValue value)
    {
        if (canAttack)
            Beats = value.isPressed;
    }
}
