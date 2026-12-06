using UnityEngine;

public class ObjectStats : MonoBehaviour
{
    public int Health;
    public bool Dragged;
    public bool Colliding;
    public Rigidbody2D rb;
    public float defaultDrag;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultDrag = rb.linearDamping;
    }
    public void TakeDamage(int damage)
    {
        Health -= damage;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision with: " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Santa"))
        {
            rb.constraints = RigidbodyConstraints2D.FreezePosition;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log("Collision Exit with: " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Santa"))
        {
            rb.constraints = RigidbodyConstraints2D.None;
        }
    }

}
