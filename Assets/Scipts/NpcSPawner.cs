using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
public class NpcSPawner : MonoBehaviour
{
    public TMP_Text naytext;
    public TMP_Text yaytext;
    //list of the different npc prefabs
    public List<GameObject> npcList = new List<GameObject>();
    private Transform spawnLocation;
    private int RanNum = 0;
    private GameObject npcSelected = null;
    private float targetTime = 5;
    public bool npcspawned = false;
    public TMP_Text orderText;
    public NpcSPawner script;
    public Drinkcheck newOrder;
    public AudioSource bellring;
    public Notepad notes;
    public bool DialogueSPW = false;
    public bool beganGame = false;
    private Billboard billboard;
    int yayamount = 0;
    int nayamount = 0;
    //tutorial npc
    void Start()
    {
        //get the componnet transform from this gameobject
        spawnLocation = GetComponent<Transform>();
    }
    public void TutNPC()
    {
        //select a random npc from the list
        RanNum = Random.Range(0, npcList.Count);
        //grab the npc from the list using the random number
        npcSelected = npcList[RanNum];
        //set npc spawned as true
        npcspawned = true;
        //spawn the npc at the position of spawn location and rotation
        GameObject newNPC = Instantiate(npcSelected, spawnLocation.position, spawnLocation.rotation);
        //  grab the npc script
        billboard = newNPC.GetComponent<Billboard>();
        //play the bell ring after 1.5 seconds
        bellring.PlayDelayed(1.5f);
        // checks if there is a script from the npc
        if (billboard != null)
        {
            //attaches all the objects needed for the npc
            billboard.NpcOrder = orderText;
            billboard.Respawn = script;
            billboard.notes = notes;
            //sets the notepad npc  script to the spawned npcs' script
            notes.npc = billboard;
            // if there is a new order
            if (newOrder != null)
            {
                //the new order equals the npcs order
                newOrder.customerOrder = billboard;
            }
    }
    }

    void Update()
    {
        //the game is started/ the tutorial is over
        if (beganGame == true)
        {
            //start a timer to spawn a new npc
            targetTime -= Time.deltaTime;
            //checks if the timer reaches 0 and a npc is not spawned
            if (targetTime <= 0.0f && npcspawned == false)
                {
                    //call timer eneded and set boolean to true
                    timerEnded();
                    npcspawned = true;
                }    
        }
    }
    void timerEnded()
    {
        //select a random npc from the list
        RanNum = Random.Range(0, npcList.Count);
        //grab the npc from the list using the random number
        npcSelected = npcList[RanNum];
        //spawn the npc at the position of spawn location and rotation
        GameObject newNPC = Instantiate(npcSelected, spawnLocation.position, spawnLocation.rotation);
        //  grab the npc script
        Billboard billboard = newNPC.GetComponent<Billboard>();
        //play the bell ring after 1.5 seconds
        bellring.PlayDelayed(1.5f);
        // checks if there is a script from the npc
        if (billboard != null)
        {
            //attaches all the objects needed for the npc
            billboard.NpcOrder = orderText;
            billboard.Respawn = script;
            billboard.notes = notes;
            //sets the notepad npc  script to the spawned npcs' script
            notes.npc = billboard;
            // if there is a new order
            if (newOrder != null)
            {
                //the new order equals the npcs order
                newOrder.customerOrder = billboard;
            }
        }
    }

    // Update is called once per frame
    public void NPCAgain()
    {
        // set began game as true once the tutorial npc is finished
        beganGame = true;
        //detatch the npc script from the notepad
        notes.npc = null;
        //sets the timer
        targetTime = 15f;
        //sets the npcspawned as false

        npcspawned = false;
    }

    public void nay()
    {
        //adds one to the incorrect order count
        nayamount += 1;
        //updates the text
        naytext.text = nayamount.ToString();
    }
    public void yay()
    {
        //adds one to the correct order count
        yayamount += 1;
        //updates the text
        yaytext.text = yayamount.ToString();
    }
}
