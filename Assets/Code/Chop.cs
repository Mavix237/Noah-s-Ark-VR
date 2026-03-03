using UnityEngine;

public class Chop : MonoBehaviour
{
    public GameObject plankPrefab;
    public int planksPerChop = 2;
    public AudioClip chopSound;
    public Transform spawnPoint;
    public int hitsToDestroy = 3;

    private AudioSource audioSource;
    private int hitCount = 0;
    private float cooldown = 0f;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (cooldown > 0) cooldown -= Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
{
    Debug.Log("Something entered trunk: " + other.gameObject.name + " tag: " + other.gameObject.tag);
    
    if (other.CompareTag("Axe") && cooldown <= 0)
    {
        cooldown = 0.5f;
        Debug.Log("Axe hit! Count: " + hitCount);

        if (chopSound != null)
            audioSource.PlayOneShot(chopSound);

        hitCount++;

        if (hitCount >= hitsToDestroy)
        {
            Debug.Log("Spawning planks at: " + spawnPoint.position);
            for (int i = 0; i < planksPerChop; i++)
            {
                Vector3 spawnPos = spawnPoint != null ?
                    spawnPoint.position :
                    transform.position + Vector3.up * 0.5f;
                GameObject plank = Instantiate(plankPrefab, spawnPos, Random.rotation);
                Debug.Log("Spawned: " + plank.name);
            }
            Destroy(gameObject);
        }
    }
}
}