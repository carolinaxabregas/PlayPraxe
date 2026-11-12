using UnityEngine;

public class Collectible : MonoBehaviour
{
    public GameObject foundAnimation;
    public float foundDuration = 2f;
    public GameObject miniVersion;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (foundAnimation != null)
        {
            GameObject fx = Instantiate(foundAnimation);
            Destroy(fx, foundDuration);
        }
        
        if (miniVersion != null)
            miniVersion.SetActive(true);

        Destroy(gameObject);
    }
}