using UnityEngine;

public class ObjectsActivator : MonoBehaviour
{
    [SerializeField] GameObject gameObject;
    public bool IsActive
    {
        get; private set;
    }

    private void Awake ()
    {
        IsActive = false;
    }

    private void OnTriggerEnter2D (Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            gameObject.SetActive(true);
            IsActive = true;
        }
    }
}
