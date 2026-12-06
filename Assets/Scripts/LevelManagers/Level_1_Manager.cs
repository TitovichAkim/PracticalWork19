using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Level_1_Manager : MonoBehaviour
{
    public PlayerInput playerInput;
    public CinemachineCamera cCamera;

    private void Start ()
    {
        playerInput.canMove = false;
        playerInput.canJump = false;
        playerInput.canAttack = false;
    }

    private void Update ()
    {
        if(!playerInput.canMove)
        {
            if (cCamera.Lens.OrthographicSize >= 0.65f )
            {
                cCamera.Lens.OrthographicSize -= Time.deltaTime * 0.5f;
            }
        }
        if(playerInput.canMove)
        {
            if(cCamera.Lens.OrthographicSize <= 2f)
            {
                cCamera.Lens.OrthographicSize += Time.deltaTime * 0.5f;
            }
        }
    }

    public void OnMove (InputValue value)
    {
        playerInput.canMove = true;
    }

}
