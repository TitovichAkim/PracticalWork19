using System;
using UnityEngine;

[RequireComponent(typeof(Health))]
public abstract class Enemy : MonoBehaviour, IDamagable
{
    public event Action<int> enemyDeath; 
    public Health health {  get; set; }
    public float attackPower;
    public float pushForce;
    public int rewardForKilling;

    void Start ()
    {
        enemyDeath += GameObject.Find("Scores").GetComponent<Scores>().GetScore;
    }

    public void Update ()
    {
        if(!health.isAlive)
        {
            Death();
        }
    }
    public abstract void Attack ();
    public void Death ()
    {
        enemyDeath?.Invoke(rewardForKilling);
        Destroy(gameObject);
    }
    private void OnCollisionEnter2D (Collision2D collision)
    {
        IDamagable damageable = collision.gameObject.GetComponent<IDamagable>();
        if(damageable != null)
        {
            damageable.health.GetDamage(attackPower);
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = new Vector2(
                ((collision.transform.position - transform.position) * pushForce).x,
                (collision.rigidbody.linearVelocity.y + 1f) * pushForce / 2);
        }
    }
}
