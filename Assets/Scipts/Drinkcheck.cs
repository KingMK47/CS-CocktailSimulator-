using UnityEngine;

public class Drinkcheck : MonoBehaviour
{
    public Billboard customerOrder;
    public Transform hand;
    public Glass glass;

    private void OnTriggerEnter(Collider other)
    {
        //checks if the glass is a child of the hand
        if (glass.transform.IsChildOf(hand))
        {
            Debug.Log("Put the glass down before submitting!");
            return;
        }
        //grabs the script of the glass
        Glass gscript = other.GetComponent<Glass>();

        if (gscript == null)
            return;
        // if the customer has given their order
        if (customerOrder.orderGiven == true)
        {
            //sets the variable targetclass as the script in the glass
            customerOrder.targetGlass = gscript;
            // Check the drink against the customer's order
            //calls the function checkorder in the customers script
            customerOrder.CheckOrder();
            print("Drink checked!");
            //reset the glass
            gscript.Reset();
        }
    }
}
