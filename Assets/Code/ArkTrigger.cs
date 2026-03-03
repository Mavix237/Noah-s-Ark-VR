using UnityEngine;

public class ArkTrigger : MonoBehaviour
{
    public WaterRise waterManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Animal"))
        {
            other.gameObject.SetActive(false);
            waterManager.AnimalSaved();
        }
    }
}