using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    GameObject[] objects;
    private ObjectStats stats;
    private Rigidbody2D rb;
    private void Start()
    {
        objects = GameObject.FindGameObjectsWithTag("Drag");
    }

    private void FixedUpdate()
    {
        
        for (int i = 0; i < objects.Length; i++) 
        {
            if (objects[i] != null)
            {
                
                stats = objects[i].GetComponent<ObjectStats>();
                rb = objects[i].GetComponent<Rigidbody2D>();
                if (!stats.Dragged)
                {


                    if (rb.linearVelocity.magnitude < 0.3f || stats.Colliding)
                    {
                        StartCoroutine(ExecuteAfterTime(1));
                    }
                    else
                    {
                        rb.linearDamping = stats.defaultDrag / 3f;
                    }
                }
                
            }
            
            
        }

    }

    IEnumerator ExecuteAfterTime(float time)
    {
        yield return new WaitForSeconds(time);

        // Code to execute after the delay
        rb.linearDamping = stats.defaultDrag;
    }
}
