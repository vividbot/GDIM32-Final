using UnityEngine;

public class AudioManager : MonoBehaviour
{

    [SerializeField] AudioSource grabbedObjectSound;
    [SerializeField] AudioSource threwObjectSound;
    [SerializeField] AudioSource droppedObjectsound;

    void Start()
    {
        Locator.Instance.PickUp.GrabbedObject += GrabbedObjectSound;
        Locator.Instance.PickUp.ThrewObject += ThrewObjectSound;
        Locator.Instance.PickUp.DroppedObject += DroppedObjectsound;
    }

    void GrabbedObjectSound()
    {
        grabbedObjectSound.Play();
    }
    void DroppedObjectsound()
    {
        droppedObjectsound.Play();
    }

    void ThrewObjectSound()
    {
        threwObjectSound.Play();
    }

}
