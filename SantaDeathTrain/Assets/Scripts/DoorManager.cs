using Unity.VisualScripting;
using UnityEngine;

public class DoorManager : MonoBehaviour
{
    [SerializeField] private GameObject linkedCarriage;
    [SerializeField] private Sprite frostedCarriage;

    private void OnDestroy()
    {
        if (linkedCarriage != null)
        {
           SpriteRenderer sr = linkedCarriage.GetComponent<SpriteRenderer>();
           sr.sprite = frostedCarriage;
        }
    }
}
