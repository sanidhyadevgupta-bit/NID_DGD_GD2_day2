using UnityEngine;

public class powerUp : MonoBehaviour
{
     public PaddleSizeController paddle;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ball"))
        {
            paddle.ActivateGrow();
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    transform.Rotate(0f, 60f * Time.deltaTime, 0f);


    }
}
