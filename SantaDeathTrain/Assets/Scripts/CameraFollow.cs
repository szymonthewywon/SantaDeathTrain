using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public GameObject FollowTarget;
    [SerializeField] private float Speed;
    [SerializeField] private float xOffset;
    [SerializeField] private float yOffset;

    void Update()
    {
        float distance = 0.01f + Mathf.Sqrt(Mathf.Abs(FollowTarget.transform.position.x - transform.position.x) + Mathf.Abs(FollowTarget.transform.position.y - transform.position.y));
        transform.position = Vector3.MoveTowards(transform.position, FollowTarget.transform.position + new Vector3(xOffset, yOffset, -10f), Speed * distance);
    }
}