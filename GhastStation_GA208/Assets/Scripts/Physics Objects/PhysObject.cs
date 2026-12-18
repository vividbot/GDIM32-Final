
using UnityEngine;

public class PhysObject : MonoBehaviour
{
    private Vector3 orginLocation;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        orginLocation = transform.position;
        Rigidbody rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("outOfBounds"))
        {
            transform.position = orginLocation;
            if (rb == null)
            {
                Debug.Log("RigidBody not found - Phys Object");
            }
            else
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

        }
    }
}
