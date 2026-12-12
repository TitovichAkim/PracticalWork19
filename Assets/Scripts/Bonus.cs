using UnityEngine;

public class Bonus : MonoBehaviour
{
    private void OnCollisionEnter2D (Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            GameObject.Find("Scores").GetComponent<Scores>().GetScore(150);
            Destroy(this.gameObject);
        }
    }
}
