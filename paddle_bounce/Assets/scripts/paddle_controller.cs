using UnityEngine;

public class paddle_controller : MonoBehaviour
{
    private Rigidbody rb;
    public float appliedForce;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 forceDir = new Vector3(0,0,0);
        if (Input.GetKey(KeyCode.LeftArrow)){
            forceDir+=Vector3.left;
        }
          if (Input.GetKey(KeyCode.RightArrow)){
            forceDir+=Vector3.right;
        }
        rb.AddForce(forceDir*appliedForce);
    }
}
