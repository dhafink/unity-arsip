using UnityEngine;

public class Collectible : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float rotationSpeed;
    public GameObject onCollectEffect;

    void Start()
    {
     transform.Rotate(0,rotationSpeed,0);  
    }

    // Update is called once per frame
    void Update()
    {
      transform.Rotate(0,0.5f,0); 
    }

    private void OnTriggerEnter(Collider other) {
        
        if (other.CompareTag("Player")) {
            
        }
        
        //Destroy the Collectible
        Destroy(gameObject);

        //instantiate the particle effect
        Instantiate(onCollectEffect,transform.position,transform.rotation);

    }
}
