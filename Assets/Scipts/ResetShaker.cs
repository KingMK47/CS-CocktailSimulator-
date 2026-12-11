using UnityEngine;

public class ResetShaker : MonoBehaviour
{
    public AudioSource bin;
    public Shaker shaker;
    public Shaker shakersc;
    void OnTriggerEnter(Collider other)
    {
        // checks if the object entered has the tag bin reset the glass list, capacity and if the shaker is grabbed
        if (other.CompareTag("Bin") && shakersc.grabbed == false)
        {
            //reset the capacity and list of the shaker
            shaker.SLiquid.Clear();
            shaker.Capacity = 0;
            print("Trashed!");
            bin.Play();
        }
    }
}
