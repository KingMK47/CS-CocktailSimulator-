using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;
public class Shaker : MonoBehaviour
{
    public int Capacity = 0;
    public AudioSource pourings;
    //public TMP_Text capacityText;
    public TMP_Text containtText;
    public Transform raycastPoint;
    public GameObject Mainbody;
    //public bool IsGrabbed = false;
    bool Pouring = false;
    public List<string> SLiquid = new List<string>();
    public ParticleSystem PourStream;
    //mixing variables
    public float ShakeAmount = 0f;
    public float ShakeRequired = 45f;
    public bool grabbed = false;
    public bool checkingLoc = false;
    public bool shaken = false;
    private bool Full = false;
    private Vector3 lastPosition;
    private Vector3 newPosition;
    
    void Start()
    {
        
    }
    void shakeyoshaker()
    {
        //sets newposition, then chekcs the distance between the new and old position
        newPosition = transform.position;
        float movement = Vector3.Distance(newPosition, lastPosition);
        //if its more than 0.05 it adds one to the amount of shakes needed
        if (movement > 0.05f)
        {
            ShakeAmount += 1;
            print("shaky");
        }
        //if the shake amount is equal to the required number set shaken to true
        if (ShakeAmount == ShakeRequired)
        {
            shaken = true;
            print("shaked");
        }
        //sets last position 
        lastPosition = newPosition;
    }
    public void StartShaking()
    {
        //sets grabbed to true, sets last location and sets shake amount to 0
        grabbed = true;
        lastPosition = transform.position;
        ShakeAmount = 0;
    }
    void Update()
    {
        //runs the function shakeyoshaker every frame if the shaker is grabbed not shaken and is full
        if (grabbed == true && shaken == false && Capacity == 100)
        {
            shakeyoshaker();
        }
        // stores the particle effect's main module in a variable allowing to control it.
        var main = PourStream.main;
        // if the capcaity is more or equal to 100 and is not full sets it to full and capcaity to 100
        if (Capacity >= 100 && Full == false)
        {
            Full = true;
            Capacity = 100;
        }
        // if the capcaity is less or equal to 0 and is  full sets it to empty and not shaken
        if (Capacity <= 0 && Full == true)
        {
            Full = false;
            shaken = false;
        }
        //changes the text to be empty but start with "Shaker contrains"
        containtText.text = "Shaker Contains:\n";

        //creates a variable to store grouped liquids, then groups each liquid together of the same name, then creates a new group using the name of the liquid and the amount of times it appears in the list
        var groupedLiquids = SLiquid
        .GroupBy(liquid => liquid)
        .Select(group => new
        {
            Name = group.Key,
            Count = group.Count()
         });
        //loops through the grouped liquids and then it adds them in the text
        foreach (var liquid in groupedLiquids)
            {
                containtText.text += liquid.Count + " " + liquid.Name + "\n";
            }
        // calculates if  raycast is pointing down and if so allows the shaker to "pour"
        float dot = Vector3.Dot(raycastPoint.forward, Vector3.down);

        if (dot > 0.7f)
        {
            Pouring = true;
        }
        else
        {
            Pouring = false;
        }
        if (Pouring)
        {
            main.loop = true;

            if (!PourStream.isPlaying)
                PourStream.Play();

            if (!pourings.isPlaying)
                pourings.Play();
        }
        else
        {
            main.loop = false;

            if (PourStream.isPlaying)
                PourStream.Stop();

            if (pourings.isPlaying)
                pourings.Stop();
        }
        //Debug.Log("Shaker sPouring: " + Pouring);
        //ray
        Ray ray = new Ray(raycastPoint.position, raycastPoint.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            GameObject hitObject = hit.transform.gameObject;

            //Debug.Log("ShakerHit: " + hitObject.name);

            // CHECK IF IT IS A FILL OBJECT AND WE ARE POURING
            if (hit.collider.CompareTag("Fill") && Pouring)
            {
                Glass Fill = hit.collider.GetComponent<Glass>();
                //chekcs if the FILL component is there, and the shaker is shaken
                if (Fill != null && shaken == true)
                {
                    Fill.Capacity += 10;
                    Capacity -= 10;
                    Debug.Log("Capacity: " + Fill.Capacity);
                    string pourLiquid = SLiquid[0];
                    Fill.GLiquid.Add(pourLiquid);
                    SLiquid.RemoveAt(0);
                }
            }
        }
        //shows ray in the scene
        Debug.DrawRay(
            raycastPoint.position,
            raycastPoint.forward * 10f,
            Color.purple
        );
    }
}