
using System.Collections;
using UnityEngine;

public class BackgroundMove : MonoBehaviour
{
    public float maxYBeforeTeleport;
    public float speed;

    public bool useFixedDeltaTime;
    private void Start()
    {
        StartCoroutine(StartMoving());
    }
    IEnumerator StartMoving()
    {
        while (true)
        {
            float delta = useFixedDeltaTime ? Time.fixedDeltaTime : Time.deltaTime;
            transform.position += Vector3.up * speed * delta;
            if (transform.position.y > maxYBeforeTeleport)
            {
                transform.position += Vector3.down * 120f;
            }
            yield return useFixedDeltaTime ? new WaitForFixedUpdate() : null;
        }
    }
}