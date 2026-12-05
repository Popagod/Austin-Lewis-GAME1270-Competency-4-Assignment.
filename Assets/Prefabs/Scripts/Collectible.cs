using UnityEngine;

public class Collectible : MonoBehaviour
{

    public float rotationSpeed;
    public GameObject onCollectEffect;

    public StarCollector _StarCollector;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed, 0);
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            // instantiate the particle effect and increase star count
            Instantiate(onCollectEffect, transform.position, transform.rotation);
            _StarCollector.IncreaseStarCount();

            // Destroy the collectible
            Destroy(gameObject);
        }
    }

}
