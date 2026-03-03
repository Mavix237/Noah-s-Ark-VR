using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class WaterRise : MonoBehaviour
{
    public float riseSpeed = 0.05f;
    public float maxHeight = 3f;
    public Transform playerCamera;
    public Transform ark;
    public int animalsNeeded = 3;
    public TMP_Text statusText;        
    public string winScene = "WinScene";
    public string loseScene = "LoseScene";

    private int animalsSaved = 0;
    private bool gameOver = false;

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (gameOver) return;

        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        if (ark != null)
            ark.position = new Vector3(
                ark.position.x,
                transform.position.y + (transform.localScale.y / 2f),
                ark.position.z
            );

        float waterSurface = transform.position.y + (transform.localScale.y / 2f);

        if (waterSurface >= playerCamera.position.y)
        {
            gameOver = true;
            if (animalsSaved >= animalsNeeded)
                Invoke(nameof(Win), 1f);
            else
                Invoke(nameof(Lose), 1f);
        }
    }

    public void AnimalSaved()
{
    animalsSaved++;
    
    UpdateUI();

    // win immediately when all animals saved
    if (animalsSaved >= animalsNeeded && !gameOver)
    {
        gameOver = true;
        Debug.Log("All animals saved, loading win scene in 2 seconds");
        Invoke(nameof(Win), 2f);
    }
}

    void UpdateUI()
{
    int remaining = animalsNeeded - animalsSaved;
    Debug.Log("UpdateUI called, remaining: " + remaining);
    if (statusText != null)
        statusText.text = remaining > 0 ? 
            $"{remaining} animals still waiting to board." : 
            "All animals are safe. Get to higher ground.";
    else
        Debug.LogError("statusText is NULL");
}

    void Win() => SceneManager.LoadScene(winScene);
    void Lose() => SceneManager.LoadScene(loseScene);
}
