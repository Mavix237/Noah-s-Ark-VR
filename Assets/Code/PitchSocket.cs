using UnityEngine;
using UnityEngine.SceneManagement;

public class PitchSocket : MonoBehaviour
{
    public float snapDistance = 0.4f;
    public string nextScene = "Room3";
    public float transitionDelay = 4f;
    public AudioClip narratorAudio;

    private bool isSealed = false;

    void Update()
    {
        if (isSealed) return;

        // find the bucket in scene
        GameObject bucket = GameObject.FindWithTag("Bucket");
        if (bucket == null) return;

        if (Vector3.Distance(transform.position, bucket.transform.position) < snapDistance)
        {
            SealArk(bucket);
        }
    }

    void SealArk(GameObject bucket)
    {
        isSealed = true;

        // snap bucket into place
        bucket.transform.position = transform.position;
        bucket.transform.rotation = transform.rotation;
        Rigidbody rb = bucket.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // play voiceover
        if (narratorAudio != null)
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = narratorAudio;
            audioSource.Play();
        }

        // load next scene after delay
        Invoke(nameof(GoToNextScene), transitionDelay);
    }

    void GoToNextScene()
    {
        SceneManager.LoadScene(nextScene);
    }
}