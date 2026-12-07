using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class FinalDoor : MonoBehaviour
{

    [SerializeField] private float timeToWait= 1f;
    private void OnDestroy()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
    }


}
