using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class PhysObject : MonoBehaviour
{
    private Vector3 orginLocation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        orginLocation = transform.position;
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("outOfBounds"))
        {
            transform.Translate(orginLocation);
        }
    }
}
