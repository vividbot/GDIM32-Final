using UnityEngine;
using UnityEngine.Splines;

public class PickupController : MonoBehaviour
{
    // Events

    public delegate void EmptyDelagate();
    public event EmptyDelagate GrabbedRat;
    public event EmptyDelagate GrabbedObject;
    public event EmptyDelagate DroppedObject;
    public event EmptyDelagate ThrewObject;

    // layer mask

    public LayerMask IgnoreMe;

    [Header("Pick Up Settings")]
    [SerializeField] Transform holdArea;
    private GameObject heldObject;
    private Rigidbody heldObjectRB;

    [Header("Physics Parameters")]
    [SerializeField] private float pickUpRange = 0.5f;
    [SerializeField] private float pickUpForce = 100f;
    [SerializeField] private float pickUpStiffness = 20f; //higher the number, less bounciness. Lower the number, more bounciness. 
    [SerializeField] private float rotationStiffness = 2f;

    [SerializeField] private float throwForce = 10f; 

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            if(heldObject == null) //if there is nothing in our hand:
            {
                RaycastHit hit;
                if(Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, pickUpRange, ~IgnoreMe)) // out from the front of the player camera with a range of the esablished pickUpRange.
                {
                    PickUpObject(hit.transform.gameObject); //Triggers PickUpObject method, GameObject found becomes "pickObject" from said method.
                }
            }
            else
            {
                DropObject();
            }
        }
        if (heldObject != null)
        {
            MoveObject();
        }

        if(Input.GetMouseButtonDown(1))
        {
            ThrowObject();
        }
    }

    void MoveObject()
    {
        if(Vector3.Distance(heldObject.transform.position, holdArea.position) > 0.1f)
        {
            Vector3 moveDirection = (holdArea.position - heldObject.transform.position);
            heldObjectRB.AddForce(moveDirection * pickUpForce);
        }
    }

    void PickUpObject(GameObject pickObject)
    {
        if(pickObject.GetComponent<Rigidbody>())
        {
            //Debug.Log("Grabbed " + pickObject.name);
            GrabbedObject?.Invoke();
            heldObjectRB = pickObject.GetComponent<Rigidbody>(); //grabs held objects RB
            heldObjectRB.useGravity = false; //prevents held object from falling
            heldObjectRB.linearDamping = pickUpStiffness; //adds a bit of drag to the object 
            heldObjectRB.angularDamping = rotationStiffness;
            //heldObjectRB.constraints = RigidbodyConstraints.FreezeRotation; //freezes the rotation of the object.

            //heldObjectRB.transform.parent = holdArea;
            heldObject = pickObject;

            if(pickObject.CompareTag("Rat")) 
            {
                pickObject.gameObject.tag = "GrabbedRat";
                GrabbedRat?.Invoke();
            }

        }
    }

    void DropObject()
    {
        //This basically undoes everything PickUpObject does.
        DroppedObject?.Invoke();
        heldObjectRB.useGravity = true;
        heldObjectRB.linearDamping = 1;
        heldObjectRB.angularDamping = 0.05f;



        heldObjectRB.AddForce(Vector3.up * -1f);

       // heldObjectRB.transform.parent = null;
        heldObject = null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 startingPOint = transform.position;
        Vector3 direction = transform.forward * pickUpRange;

        Gizmos.DrawRay(startingPOint, direction);
    }

    void ThrowObject()
    {
        if(heldObjectRB != null)
        {
            ThrewObject?.Invoke();
            heldObjectRB.AddForce(transform.forward * throwForce);
            heldObjectRB.useGravity = true;
            heldObjectRB.linearDamping = 1;
            heldObjectRB.angularDamping = 0.05f;
        }


        heldObject = null;    }

    //https://www.youtube.com/watch?v=6bFCQqabfzo Utilized this tutorial, though I edited it in terms of organization and some variables, also added the gizmo.
    //gone thru and added comments explaining what the code does
    //-Sjofn
}
