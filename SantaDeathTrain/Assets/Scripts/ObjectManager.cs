using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    GameObject[] objects;
    private ObjectStats stats;
    private void Start()
    {
        objects = GameObject.FindGameObjectsWithTag("Drag");
    }

    private void Update()
    {
        
        for (int i = 0; i < objects.Length; i++) 
        {
            stats = objects[i].GetComponent<ObjectStats>();
            if (!stats.Dragged && objects[i]) 
            { }
        }

    }
}
