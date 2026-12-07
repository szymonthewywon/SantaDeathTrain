using UnityEngine;

public class ObjectStats : MonoBehaviour
{
    public int Health;
    public bool Dragged;
    public bool Colliding;
    public Rigidbody2D rb;
    public float defaultDrag;
    public float defaultMass;
    public float collisionMass;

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
        if (rb == null) return;
        if (gameObject.CompareTag("Door"))
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
        else if (collision.gameObject.CompareTag("Santa"))
        {
            rb.mass = collisionMass;
        }
        
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (rb == null) return;
        if (collision.gameObject.CompareTag("Santa"))
        {
            rb.mass = defaultMass;
        }
    }

}
