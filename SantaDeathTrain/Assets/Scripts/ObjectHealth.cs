using UnityEngine;

public class ObjectHealth : MonoBehaviour
{
    public int Health;

    public void TakeDamage(int damage)
    {
        Health -= damage;
    }

}
