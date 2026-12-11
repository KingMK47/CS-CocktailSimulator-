using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System;
public class Glass : MonoBehaviour
{
    public Respawn respawn;
    public List<string> GLiquid = new List<string>();
    public int Capacity = 0 ;
    public GameObject Glasse;
    string SliceName;
    private bool Sliceadded = false;

    // Update is called once per frame
    void Update()
    {
        //makes sure capactiy stays at 100
        if (Capacity >= 100)
        {
            Capacity = 100;
        }
    }
    public void Reset()
    {
        //resets the glass position
        respawn.drinkreset();
        //resets the capacity and lists
        Capacity = 0;
        GLiquid.Clear();
        //removes the slice from the glass by destroying it and resets the boolean
        if (Sliceadded == true)
        {
            Destroy(Glasse.transform.GetChild(0).gameObject);
            Sliceadded = false;
        }
    }
    public void children()
    {
        //check how many children are attched to the slice spot on the glass
        int childCount = Glasse.transform.childCount;
        print(childCount);
        //if its equal to one
        if (childCount == 1)
        {
            //get the name and if its either lemon or orange add it to the list
            print("SLICE FOUND");
            SliceName = Glasse.transform.GetChild(0).name;
            if (SliceName.Contains("GrabLemon"))
            {
                print("LEMON");
                Lemon();
            }
            else if (SliceName.Contains("GrabOrange"))
            {
                print("ORANGE");
                Orange();
            }
        }
    }
    void Orange()
    {
        //adds the slice to the list and makes the boolean true so no more are added
        print("is orange added?");
        if (Sliceadded == false)
        {
            print("addedOrak");
            Sliceadded = true;
            GLiquid.Add("GrabOrange");
        }
    }
    void Lemon()
    {
        //adds the slice to the list and makes the boolean true so no more are added
        print("is lemon added?");
        if (Sliceadded == false)
        {
            print("addedLek");
            Sliceadded = true;
            GLiquid.Add("GrabLemon");
        }
    }
}
