using UnityEngine;

public class Welcomebackslice : MonoBehaviour
{
    public GameObject slice;
    public GameObject sliceagain;
    public Transform spawnposition;
    private bool slicehere = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //gets the transform of the spawn point
       spawnposition = transform;
    }

    // Update is called once per frame
    void Update()
    {
        //checks if the slice isnt destroyed/ if its in the scene
        if (slice == null)
        {
            //calls reslice
            RESlice();
        }
    }
    void RESlice()
    {
        //a new slice is spawned in from a pregab and spawns it at the position of a spawn point
        GameObject newSlice =  Instantiate(sliceagain, spawnposition.position, spawnposition.rotation);
        //adds the new slice to the gameobject variable 
        slice = newSlice;
    }   
}
