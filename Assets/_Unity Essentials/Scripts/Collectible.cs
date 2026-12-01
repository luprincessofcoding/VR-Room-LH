using UnityEngine;

public class Collectible : MonoBehaviour
{

    [Header("Points (positif = bonus, négatif = malus)")]
    public int pointValue = 10;

    public float rotationSpeed;
    public GameObject onCollectEffect;

    private bool collected = false; // to avoid counting the same cheese twice

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed, 0);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            // Add or loose points to score
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(pointValue);
            }

            if (onCollectEffect != null)
            {
                Instantiate(onCollectEffect, transform.position, transform.rotation);
            }

            Destroy(gameObject);
        }
    }
}




  
