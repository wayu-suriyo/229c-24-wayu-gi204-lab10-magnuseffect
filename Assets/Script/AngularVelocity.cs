using UnityEngine;

public class AngularVelocity : MonoBehaviour
{
    public float angularSpeed = 5f;
    Rigidbody rb;

    void Start() 
    { 
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            rb.angularVelocity = new Vector3(0, angularSpeed, 0); 
        }
        else
        {
            rb.angularVelocity = Vector3.zero;
        }
    }
}