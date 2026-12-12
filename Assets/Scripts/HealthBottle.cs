using UnityEngine;

public class HealthBottle : MonoBehaviour
{
    private void OnTriggerEnter2D (Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            collision.GetComponentInParent<Health>().GetHealth(100);
            Destroy(gameObject);
        }
    }
}
