using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class NoahNPC : MonoBehaviour
{
    [Header("NPC Models")]
    public GameObject noahWorking;
    public GameObject noahHappy;    

    [Header("UI")]
    public GameObject popupUI;
    public TextMeshProUGUI popupText;
    public string busyMessage = "I must keep building. The Lord said rain is coming.";
    public string happyMessage = "It is done. By His grace, the ark stands complete. Follow me.";

    [Header("Scene Transition")]
    public string nextScene = "Room2";
    public float autoTransitionTime = 3f;

    private bool isHappy = false;
    private bool transitioning = false;

    void Start()
    {
        noahWorking.SetActive(true);
        noahHappy.SetActive(false);
        popupUI.SetActive(true);
        popupText.text = busyMessage;
    }

    public void SetHappy()
    {
        if (isHappy) return;
        isHappy = true;

        noahWorking.SetActive(false);
        noahHappy.SetActive(true);

        popupText.text = happyMessage;

        Invoke(nameof(GoToNextScene), autoTransitionTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isHappy && !transitioning)
        {
            transitioning = true;
            GoToNextScene();
        }
    }

    void GoToNextScene()
    {
        SceneManager.LoadScene(nextScene);
    }
}
