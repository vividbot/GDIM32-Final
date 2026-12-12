using UnityEngine;
using UnityEngine.Splines;

public enum RatStates
{
    Running,
    Grabbed,
    Thrown,
}

public class RatMovement : MonoBehaviour
{
    //State Machine
    [SerializeField] RatStates currentState;
    [SerializeField] Animator RatAnimator;

    private void Start()
    {
        Locator.Instance.PickUp.GrabbedRat += RatHasBeenGrabbed;
    }

    public void Update()
    {
        UpdateAnimator();

        if (currentState == RatStates.Running)
        {
            GetComponent<SplineAnimate>().enabled = true;
        }
        if(currentState == RatStates.Grabbed)
        {
            GetComponent<SplineAnimate>().enabled = false;
        }
    }

    public void RatHasBeenGrabbed()
    {
        if(gameObject.CompareTag("GrabbedRat"))
        {
            currentState = RatStates.Grabbed;
            RatAnimator.SetBool("IsPickedUp", true);
        }
    }

    public void UpdateAnimator()
    {
        if(currentState == RatStates.Grabbed)
        {
            //set animator to grabbed or ragdoll
        }
        else if(currentState == RatStates.Running)
        {
            //set animator to running
        }
        else if (currentState == RatStates.Thrown)
        {
            //set animator to thrown or ragdoll

        }
    }

    //-Sjofn

}
