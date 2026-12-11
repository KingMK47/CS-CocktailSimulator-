using UnityEngine;

public class Respawn : MonoBehaviour
{
    private Rigidbody RB;
    private Vector3 originalPos;

    void Start()
    {
        //grab orignal position and rigidy body componnet
        originalPos = transform.position;
        RB = GetComponent<Rigidbody>();
    }

    void OnTriggerEnter(Collider other)
    {
        //checks if the object entered has the tag offtable
        if (other.CompareTag("OffTable"))
        {
            //resets the position to the original posiotion and resets the angular and linear velocity
            transform.position = originalPos;

            RB.linearVelocity = Vector3.zero;
            RB.angularVelocity = Vector3.zero;

            print("RESET!");
        }
    }
    //only called by glass to reset its position when ever the order is checked by the customer
    public void drinkreset()
    {
        //resets the position to the original posiotion and resets the angular and linear velocity
        transform.position = originalPos;

        RB.linearVelocity = Vector3.zero;
        RB.angularVelocity = Vector3.zero;

        print("RESET!");
    }
}