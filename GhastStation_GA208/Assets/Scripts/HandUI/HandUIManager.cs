using UnityEngine;

public class HandUIManager : MonoBehaviour
{
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
        Locator.Instance.PickUp.GrabbedObject += GrabbedObjectAnim;
        Locator.Instance.PickUp.ThrewObject += ThrewObjectAnim;
        Locator.Instance.PickUp.DroppedObject += IdleAnim;

    }

    public void GrabbedObjectAnim()
    {
        animator.SetBool("isGrabbing", true);
        animator.SetBool("isThrowing", false);
        animator.SetBool("isIdle", false);
    }
    public void ThrewObjectAnim()
    {
        animator.SetBool("isThrowing", true);
        animator.SetBool("isIdle", false);
        animator.SetBool("isGrabbing", false);
    }
    public void IdleAnim()
    {
        animator.SetBool("isIdle", true);
        animator.SetBool("isGrabbing", false);
        animator.SetBool("isThrowing", false);
    }

}
