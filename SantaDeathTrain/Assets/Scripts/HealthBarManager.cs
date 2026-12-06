using UnityEngine;

public class HealthBarManager : MonoBehaviour
{
    private SantaManager santaManager;
    private void Start()
    {
        santaManager = GameObject.FindGameObjectWithTag("Santa").GetComponent<SantaManager>();
    }

    private void Update()
    {
        if (santaManager == null) return;
        float healthPercentage = (santaManager.SantaFrostLimit - santaManager.SantaFrost) / santaManager.SantaFrostLimit;
        transform.localScale = new Vector3(healthPercentage, 1f, 1f);
    }
}
