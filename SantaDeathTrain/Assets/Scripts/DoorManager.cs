using Unity.VisualScripting;
using UnityEngine;

public class DoorManager : MonoBehaviour
{
    [SerializeField] private GameObject linkedCarriage;
    [SerializeField] private Sprite frostedCarriage;
    [SerializeField] private Sprite giftTable;
    [SerializeField] private Sprite giftChair;
    [SerializeField] private Sprite giftPumpkin;
    [SerializeField] private GameObject furniture;

    private void OnDestroy()
    {
        if (linkedCarriage != null)
        {
           SpriteRenderer sr = linkedCarriage.GetComponent<SpriteRenderer>();
           sr.sprite = frostedCarriage;

           foreach (Transform childTransform in furniture.transform.GetComponentsInChildren<Transform>())
           {
                
                if(childTransform.gameObject.tag == "Drag") 
                {
                    
                    SpriteRenderer spriteRenderer = childTransform.GetComponent<SpriteRenderer>();
                    string name = childTransform.gameObject.name;
                    
                    if (name.Contains("Table")) 
                    {
                        Debug.Log(childTransform.name);
                        spriteRenderer.sprite = giftTable;
                        childTransform.gameObject.tag = "Untagged";
                    }
                    else if (name.Contains("Chair")) 
                    {
                        Debug.Log(childTransform.name);
                        spriteRenderer.sprite = giftChair;
                        childTransform.gameObject.tag = "Untagged";
                    }
                    else if (name.Contains("Pumpkin"))
                    {
                        Debug.Log(childTransform.name);
                        spriteRenderer.sprite = giftPumpkin;
                        childTransform.gameObject.tag = "Untagged";
                    }
                }
               
           }
        }
    }
}
