using UnityEngine;
using TMPro;

public class PlankPile : MonoBehaviour
{
    [Header("Settings")]
    public int planksNeeded = 5;
    public TextMeshProUGUI counterText;
    public NoahNPC noah;

    private int planksDelivered = 0;

    private void OnTriggerEnter(Collider other)
{
    Debug.Log("Something hit pile: " + other.name + " tag: " + other.tag);
    
    if (other.CompareTag("Plank"))
    {
        planksDelivered++;
        Debug.Log("Plank delivered! Count: " + planksDelivered + "/" + planksNeeded);
        UpdateUI();
        Destroy(other.gameObject);

        if (planksDelivered >= planksNeeded)
        {
            Debug.Log("Threshold reached, calling SetHappy");
            if (noah == null)
                Debug.LogError("NOAH IS NULL - not assigned in Inspector!");
            else
                noah.SetHappy();
        }
    }
}

void UpdateUI()
{
    Debug.Log("UpdateUI called, counterText is: " + (counterText == null ? "NULL" : "assigned"));
    if (counterText != null)
        counterText.text = $"Planks: {planksDelivered}/{planksNeeded}";
}
}