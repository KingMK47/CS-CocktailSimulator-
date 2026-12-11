using UnityEngine;

public class LemonSLice : MonoBehaviour
{
    public Collider physicalCollider;
    private Vector3 originalPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        //gets the rigidbody component of the slice
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        //if the entered object is the lemonspot(Slice spot) and doesnt have a child gameobject
        if (other.gameObject.name == "LemonSpot" && other.transform.childCount == 0)
        {
            //disbale the physics collider
            physicalCollider.enabled = false;
            //freeze the rigidbody
            rb.constraints = RigidbodyConstraints.FreezeAll;
            //get the positions of the slice spot
            Transform sliceSpot = other.transform;
            //set parent as nothing
            transform.SetParent(null);
            //game object is change to untagged so it cant be grabbed off the glass
            gameObject.tag = "Untagged";
            //position is set the slice spot
            gameObject.transform.position = sliceSpot.position;
            //rotation is set the slice spot
            gameObject.transform.rotation = sliceSpot.rotation;
            transform.SetParent(other.transform);
        }
        //if the object has the tag bin
         if (other.CompareTag("Bin"))
        {
            //renable the physics collider
            physicalCollider.enabled = true;
            //set parent to nothing
            transform.SetParent(null);
            //give the grab tag
            gameObject.tag = "Grab";
            //set the position to its original position
            transform.position = originalPos;
            //set it linear and angualr velocity to zero
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            //remove the rigid body contraints
            rb.constraints = RigidbodyConstraints.None;
        }
        
    }
}
