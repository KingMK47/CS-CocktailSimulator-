using DG.Tweening;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class Billboard : MonoBehaviour
{
    public List<Sprite> icons = new List<Sprite>();
    public SpriteRenderer  iconImage;
    public TMP_Text howMuch;
    public Animator Speech;
    public AudioSource Happy;
    public ParticleSystem HappyParticle;
    public AudioSource Angry;
    public ParticleSystem AngryParticle;
    public Glass targetGlass;
    public NpcSPawner Respawn;
    public TMP_Text NpcOrder;
    public Notepad notes;

    private List<string> AllLiquids = new List<string>()
    {
        "Vodka", "Gin", "Rum", "Tequila", "Whiskey",
         "Lemon", "Lime", "Orange",
          "Cranberry", "Pineapple", "Coke",
           "Sprite", "Tonic", "Prosecco", "Champagne", "Fireball","Soju" 
    };
    public List<string> Order = new List<string>()
    {
        
    };
    public List<int> OrderShots = new List<int>()
    {
        
    };
    private List<string> Toppings = new List<string>()
    {
        "GrabLemon", "GrabOrange", "Nothing"
    };
    private int mixer1number = 0;
    private int mixer2number = 0;
    private int Toppingnumber = 0;
    //private int Toppingnumber = 0;
    private int Shotsmixer1 = 0;
    private int Shotsmixer2 = 10;
    private string mixer1 = null;
    private string mixer2 = null;
    private string topping = null;
    //private string topping = null;
    public bool orderGiven = false;
    public bool interactedwith = false;
    private int location ;
    

    void Start()
    {   
        //move the character using DoTween to infront of the bar from the spawn position
        transform.DOMove(new Vector3(-7,0.75f,-4.785f),3);
        transform.DORotate(new Vector3(0, 90, 0),3);     
    }
    void Update()
    {
        
    }
    public IEnumerator timerEnded()
    {
        //if the order hasnt been given
        if (orderGiven == false)
            {
                //immiedattly sets the bool to true so no order is generated twice
                orderGiven = true;
                notes.ordertaken = true;
            // Clear any previous order
                Order.Clear();
                OrderShots.Clear();
                //calls the trigger from the speech bubble animator
                Speech.SetTrigger("Start");
                print("startedanimation");
                //waits 2 seconds then generated the  drinks
                yield return new WaitForSeconds(2f);
                print("timerended");
                // Choose two different liquids using random numbers
                mixer1number = Random.Range(0, AllLiquids.Count);
                print("drink1");
                do
                {
                    mixer2number = Random.Range(0, AllLiquids.Count);
                }
                while (mixer2number == mixer1number);
                print("drink2");
                // choose a topping
                Toppingnumber = Random.Range(0, Toppings.Count);
                //generates the amount of shots of each drink
                Shotsmixer1 = Random.Range(1, 9);
                Shotsmixer2 = 10 - Shotsmixer1;
                //gets the liquid into a variable from the list from the number generated earlier
                mixer1 = AllLiquids[mixer1number];
                mixer2 = AllLiquids[mixer2number];
                topping = Toppings[Toppingnumber];
                //add the first drink and amount into the order list, its gives the values to the notepad which then runs UpdateUI, it also chooses the icon from the icon list to match the name of the liquid and displays it using the image gameobject
                Order.Add(mixer1);
                notes.notedrink1 = mixer1;
                notes.amount1 = Shotsmixer1;
                notes.UpdateUI();
                location = icons.FindIndex(icon => icon.name == mixer1);
                iconImage.sprite = icons[location];
                OrderShots.Add(Shotsmixer1);
                howMuch.text = Shotsmixer1.ToString() + "";
                print("speechbubbleupdated");
                //waits 2 seconds 
                yield return new WaitForSeconds(2f);
                ////add the second drink and amount into the order list, its gives the values to the notepad which sets part2 to true and then runs UpdateUI again to add the order at the same time its shown in the speechbubble, it also chooses the icon from the icon list to match the name of the liquid and displays it using the image gameobject
                notes.part2 = true;
                Order.Add(mixer2);
                notes.notedrink2 = mixer2;
                notes.amount2 = Shotsmixer2;
                notes.UpdateUI();
                location = icons.FindIndex(icon => icon.name == mixer2);
                iconImage.sprite = icons[location];
                OrderShots.Add(Shotsmixer2);
                howMuch.text = Shotsmixer2.ToString() + "";
                //waits 2 seconds 
                yield return new WaitForSeconds(2f);
                //if the topping is something, set the notepad bool to true and runs notepad.updateUI() again to update the UI, add the topping to the list and adds the count 1 to the amount list, then it sets the value of the slice in notepad to the toppig nmae and then chooses the icon from the icon list to match the name of the liquid and displays it using the image gameobject
                if (topping != "Nothing")
                {
                    notes.slice = true;
                    Order.Add(topping);
                    OrderShots.Add(1);
                    notes.noteSlice = topping;
                    notes.UpdateUI();
                    location = icons.FindIndex(icon => icon.name == topping);
                    iconImage.sprite = icons[location];
                    howMuch.text = "";
                }

                //get rid of the speechubble,image and textmesh after 5 seconds
                Debug.Log("Order generated once!");
                Destroy(iconImage, 5f);
                Destroy(Speech.gameObject, 5f);
                Destroy(howMuch, 5f);
        }
    }
public void CheckOrder()
{
    //checks if there is a glass
    if (targetGlass == null)
    {
        Debug.LogError("No Glass assigned!");
        return;
    }

    // this makes a dictionary that stores a string and an int together, it also ignores capitalisation of the strings.for what is in the order list(it is named expected as the npc is expecting this)
    Dictionary<string, int> expected =
        new Dictionary<string, int>(
            System.StringComparer.OrdinalIgnoreCase);
    //checks if i is smaller than the amount of thigns in roder , then adds 1 to i every time its ran, 
    for (int i = 0; i < Order.Count; i++)
    {
        //gets the number of shots requested of every liquid of the customer at the index of i
        expected[Order[i]] = OrderShots[i];
    }

    // this makes a dictionary that stores a string and an int together, it also ignores capitalisation of the strings.for what is in the glass list(named actual as this is what the player made )
    Dictionary<string, int> actual =
        new Dictionary<string, int>(
            System.StringComparer.OrdinalIgnoreCase);

    //loops for each liquid in the list, the code under adds the list of liquid in the glass script to the actual dictionary.
    foreach (string liquid in targetGlass.GLiquid)
    {   
        //this checks the dictionary if it contains a liquid if it does it will add one to its count in the dictionary.
        if (actual.ContainsKey(liquid))
        {
            actual[liquid]++;
        }
        else
        {
            //if the liquid doesnt exist in the dictionary, it adds it into the dictionary with a count of 1
            actual.Add(liquid, 1);
        }
    }

    // checks if the two dictionarys have the same liquids
    bool correct = expected.Count == actual.Count;
    //this loops checks for the amount of each liquid to see if the two dictionaries match with each other
    foreach (var item in expected)
    {
        //this checks if the ingredient is missing from the glass or if the amount of a liquid is incorrect
        if (!actual.ContainsKey(item.Key) ||
            actual[item.Key] != item.Value)
        {
            correct = false;
            break;
            //stops the loop as the order has been made wrong no need to check the rest
        }
    }
    //checks if correct is true
    if (correct)
        {
            notes.ordertaken = false;
            Respawn.yay();
            Happy.Play();
            HappyParticle.Play();
            print("Correct order!");
            Destroy(gameObject, 5f);
            Respawn.NPCAgain();
        }
        //if the order isnt correct
        else
        {
            notes.ordertaken = false;
            Respawn.nay();
            Angry.Play();
            AngryParticle.Play();
            print("Wrong drink!");
            Destroy(gameObject, 5f);
            Respawn.NPCAgain();
        }
    }

}
