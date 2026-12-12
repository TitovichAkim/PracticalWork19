using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Level_2_Manager : MonoBehaviour
{
    public PlayerInput playerInput;
    public ObjectsActivator jumpActivator;

    private void Start ()
    {
        playerInput.canMove = true;
        playerInput.canJump = false;
        playerInput.canAttack = false;
    }

    void Update ()
    {
        if (!playerInput.canJump)
        {
            playerInput.canJump = jumpActivator.IsActive;
        }
    }

}
