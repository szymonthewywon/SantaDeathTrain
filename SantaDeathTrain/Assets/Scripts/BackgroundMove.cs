using System.Collections;
using UnityEngine;

public class BackgroundMove : MonoBehaviour
{
    public float maxYBeforeTeleport;
    public float speed;
    private void FixedUpdate()
    {

            Move();
    }
    void Move()
    {
        transform.position += Vector3.up * speed;
        if (transform.position.y > maxYBeforeTeleport)
        {
            transform.position += Vector3.down * 120f;
        }
    }
}