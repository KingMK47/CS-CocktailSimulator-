using UnityEngine;

public class ResetGlass : MonoBehaviour
{
    public AudioSource bin;
    public Glass glass;
    void OnTriggerEnter(Collider other)
    {
        //checks if the object entered has the tag bin reset the glass list, capacity
        if (other.CompareTag("Bin") )
        {
            glass.GLiquid.Clear();
            glass.Capacity = 0;
            print("Trashed!");
            bin.Play();
        }
    }
}
