using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
                        StartCoroutine(ExecuteAfterTime(1, objects[i]));

                    }
                    else
                    {
                        rb.linearDamping = stats.defaultDrag / 3f;
                    }
                }
                
            }
            
            
        }

    }

    IEnumerator ExecuteAfterTime(float time, GameObject selectedObject)
    {
        yield return new WaitForSeconds(time);

        // Code to execute after the delay
        if(selectedObject != null) 
        { selectedObject.GetComponent<Rigidbody2D>().linearDamping = selectedObject.GetComponent<ObjectStats>().defaultDrag; }
        
    }
}
