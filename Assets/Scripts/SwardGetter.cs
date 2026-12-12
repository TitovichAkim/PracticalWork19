using UnityEngine;

public class SwardGetter : MonoBehaviour
{
    private void OnCollisionEnter2D (Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") )
        {
            collision.gameObject.GetComponent<PlayerInput>().canAttack = true;
            Destroy(this.gameObject);
        }
    }
}
