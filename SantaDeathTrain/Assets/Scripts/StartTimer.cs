using System.Collections;
using TMPro;
using UnityEngine;


public class StartTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public GameObject santa;
    private int currentMeters = 1000;
    public GameObject eerie;
    public GameObject santaSong;
    public float time;

    private void Start()
    {
        santa = GameObject.FindGameObjectWithTag("Santa");
        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        float elapsedTime = 0f;
        while (elapsedTime < time)
        {
            elapsedTime += Time.deltaTime;
            currentMeters = Mathf.CeilToInt(
                Mathf.Lerp(1000, 0, elapsedTime / time)
            );
            timerText.text = "SANTA IS " + currentMeters + "M AWAY";
            yield return null;
        }
        timerText.text = "SANTA IS HERE";
        yield return new WaitForSeconds(3f);
        santa.GetComponent<SantaManager>().StartFrost();
        timerText.gameObject.SetActive(false);
        eerie.gameObject.SetActive(false);
        santaSong.gameObject.SetActive(true);
    }

    
}