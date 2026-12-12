using Unity.Cinemachine;
using UnityEngine;
using TMPro;
using static UnityEditor.Rendering.MaterialUpgrader;

public class Level_5_Manager : MonoBehaviour
{
    public PlayerInput playerInput;
    public Health playerHealth;

    private void Start ()
    {
        playerInput.canMove = true;
        playerInput.canJump = true;
        playerInput.canAttack = true;
        playerHealth.EstablishInitialHealth(1f);
    }
}
