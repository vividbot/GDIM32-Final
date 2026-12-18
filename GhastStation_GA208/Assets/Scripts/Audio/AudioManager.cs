using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Quest Audio")]

    [SerializeField] AudioSource questAssignedAudio;
    [SerializeField] AudioSource grabbedObjectSound;
    [SerializeField] AudioSource threwObjectSound;
    [SerializeField] AudioSource droppedObjectsound;





    void Start()
    {
        Locator.Instance.NPCInteract.QuestAssigned += PlayQuestAssigned;
        Locator.Instance.PickUp.GrabbedObject += GrabbedObjectSound;
        Locator.Instance.PickUp.ThrewObject += ThrewObjectSound;
        Locator.Instance.PickUp.DroppedObject += DroppedObjectsound;
    }
    void PlayQuestAssigned()
    {
        Debug.Log("play quest sound");

        questAssignedAudio.Play();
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
