using UnityEngine;

public class TrainingDummy : Enemy
{
    private void Awake ()
    {
        health = GetComponent<Health>();
    }
    public override void Attack ()
    {

    }
}
