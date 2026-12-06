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

}
