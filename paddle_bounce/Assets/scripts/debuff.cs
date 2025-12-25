using UnityEngine;

public class debuff : MonoBehaviour
{
    public PaddleSizeController paddle;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ball"))
        {
            paddle.ActivateShrink();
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

    }
}
