using UnityEngine;

public class BackgroundMove : MonoBehaviour
{
    public float maxYBeforeTeleport;
    public float speed;
    private void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
        if (transform.position.y > maxYBeforeTeleport)
        {
            transform.position += Vector3.down * 120f;
        }
    }
}