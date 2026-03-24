using UnityEngine;
using UnityEngine.InputSystem;

public class MagnusEffect : MonoBehaviour
{
    public float kickForce = 0f;
    public float spinAmount = 0;
    public float magnusStrength = 0f;
    private Rigidbody rb;
    private bool isShoot = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isShoot)
        {
            rb.AddForce(Vector3.forward * kickForce, ForceMode.Impulse);
            rb.AddTorque(Vector3.up * spinAmount);
            isShoot = true;
        }
    }

    void FixedUpdate()
    {
        if (!isShoot) return;
        Vector3 velocity = rb.linearVelocity;
        Vector3 spin = rb.angularVelocity;

        Vector3 magnusForce = magnusStrength * Vector3.Cross(spin, velocity);
        rb.AddForce(magnusForce);
    }
}