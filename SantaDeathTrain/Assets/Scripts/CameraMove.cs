using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    private float horizontal;
    private float vertical;

    [SerializeField] private Rigidbody2D rb;


    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
    }
    private void FixedUpdate()
    {
        if (horizontal == 0 || vertical == 0)
        {
            rb.linearVelocity = new Vector2(horizontal * speed, vertical * speed);
        }
        else
        {
            float diagonalSpeed = speed * 0.7f;
            rb.linearVelocity = new Vector2(horizontal * diagonalSpeed, vertical * diagonalSpeed);
        }


    }

   
}