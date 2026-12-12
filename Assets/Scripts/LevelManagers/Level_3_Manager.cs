using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Level_3_Manager : MonoBehaviour
{
    public PlayerInput playerInput;

    private void Start ()
    {
        playerInput.canMove = true;
        playerInput.canJump = true;
        playerInput.canAttack = false;
    }

}
