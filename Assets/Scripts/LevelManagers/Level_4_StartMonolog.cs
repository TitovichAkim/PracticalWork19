using UnityEngine;

public class Level_4_StartMonolog:MonoBehaviour
{
    public Level_4_Manager manager;

    private void OnTriggerEnter2D (Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            PlayerInput playerInput = collision.gameObject.GetComponentInParent<PlayerInput>();
            playerInput.manager.enabled = false;
            manager.StartDialog();
        }
    }
}
