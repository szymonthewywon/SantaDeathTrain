using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class Dragger : MonoBehaviour
{
    private Rigidbody2D dragRB;

    private GameObject draggedObject;

    public float forceMultiplier;
    private float distanceFromCursor;
    private float lastDistance;
    public float distanceThreshold;
    private float velocitySimilarity;

    private Vector2 tempVelocity;
    private Vector2 currentPos;
    private Vector2 lastPos;

    private bool m1Up;
    private bool m1Down;
    

    Vector2 mousePos;
    Vector2 lastMousePos;
    delegate void Delegate();

    Delegate currentState;

    private void Start()
    {
        currentState = CheckState;
    }
    private void Update()
    {
        GetMousePos();
        if (Input.GetMouseButtonDown(0))
        {
            m1Down = true;
            m1Up = false;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            m1Up = true;
            m1Down = false;
        }
    }
    private void FixedUpdate()
    {
        
        if (currentState != null) 
        {
            currentState();
        }
    }


    private void CheckState()
    {
        try
        {

            Collider2D[] collidersUnderMouse = new Collider2D[4];
            int numCollidersUnderMouse = Physics2D.OverlapPoint(mousePos, new ContactFilter2D(), collidersUnderMouse);

            for (int i = 0; i < numCollidersUnderMouse; i++)
            {
                // Check if collidersUnderMouse[i] is the type of object you want using tags or GetComponent()
                // Then do what you want to it
                if (collidersUnderMouse[i].gameObject.tag == "Drag")
                {
                    //highlight object

                    if (m1Down) 
                    {
                        draggedObject = collidersUnderMouse[i].gameObject;
                        currentState = DragState;
                        draggedObject.GetComponent<ObjectStats>().Dragged = true;
                        dragRB = draggedObject.GetComponent<Rigidbody2D>();
                        dragRB.linearDamping = 0f;
                        Debug.Log("Dragging");
                        break;
                    }
  
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    private void DragState() 
    {
        if (m1Up)
        {
            if (draggedObject != null)
            {
                draggedObject.GetComponent<ObjectStats>().Dragged = false;
                dragRB = null;
                draggedObject = null;
            }
            Debug.Log("Stopped Drag");
            
            currentState = CheckState;
        }

        if (draggedObject != null) 
        {
            
            DragObject();
        }

    }

    private void GetMousePos() 
    {
        lastMousePos = mousePos;
        mousePos = new Vector2(Camera.main.ScreenToWorldPoint(Input.mousePosition).x,
            Camera.main.ScreenToWorldPoint(Input.mousePosition).y);
    }

    private void DragObject() 
    {
 
        Vector2 DragDirection = new Vector2(mousePos.x - draggedObject.transform.position.x,
            mousePos.y - draggedObject.transform.position.y);
        
        Debug.Log("Dragging");
        distanceFromCursor = DragDirection.magnitude;

        dragRB.AddForce(forceMultiplier * Time.fixedDeltaTime * DragDirection);

        // how much velocity is pointing in the direction of the drag direction
        velocitySimilarity = Vector2.Dot(DragDirection.normalized, dragRB.linearVelocity.normalized);
        if (velocitySimilarity < 0.1f)
        {
            // get the perpendicular drag direction and compare it to the velocity again, then apply force damping
            Vector2 perpendicularDragDirection = Vector2.Perpendicular(DragDirection);
            float orbitValue = Vector2.Dot(perpendicularDragDirection.normalized, dragRB.linearVelocity.normalized);
            dragRB.AddForce(forceMultiplier * 0.55f * (-Mathf.Sign(orbitValue) * perpendicularDragDirection) * Time.fixedDeltaTime);
        }

        if (distanceFromCursor < 0.5f)
        {
            dragRB.linearVelocity = Mathf.Lerp(dragRB.linearVelocity.magnitude, 0f, 0.2f) * dragRB.linearVelocity.normalized;
        }

        /*if(distanceFromCursor < 0.05f && mouseDelta < 0.22f) 
        {
            dragRB.MovePosition(mousePos);
            lastPos = currentPos;
            currentPos = dragRB.transform.position;
            tempVelocity = currentPos - lastPos;
            dragRB.linearVelocity = tempVelocity * 50f;
        }
        else 
        {

            

            
        }*/

    }
}
