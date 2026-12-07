using System.Collections;
using UnityEngine;

public class BackgroundMove : MonoBehaviour
{
    public float maxYBeforeTeleport;
    public float speed;

    private void Start()
    {
        StartCoroutine(StartMoving());
    }
    IEnumerator StartMoving()
    {
        while (true)
        {
        transform.position = new Vector3(transform.position.x, transform.position.y + speed, transform.position.z);
        if (transform.position.y > maxYBeforeTeleport)
        {
        transform.position = new Vector3(transform.position.x, transform.position.y - 120f, transform.position.z);
        }
        yield return null;
        }
        

    }
}
