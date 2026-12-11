using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class Notepad : MonoBehaviour
{
    public TMP_Text nay;
    public TMP_Text yay;

    public bool ordertaken = false;
    public Billboard npc;
    public NpcSPawner spw;
    public TMP_Text text;
    public Image icon1;
    public Image icon2;
    public Image icon3;
    private int location ;
    public string notedrink1;
    public int amount1 ;
    public string notedrink2;
    public int amount2 ;
    public string noteSlice;
    public bool slice = false;
    public bool part2 = false;
    private int slicenum = 1;
    public List<Sprite> icons = new List<Sprite>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    public void takeOrder()
    {
        if (spw.npcspawned == true && ordertaken == false)
        {
            //start the npc order
            StartCoroutine(npc.timerEnded());
            //sets the npc order list text to nothing
            text.text = "";
            //set the sprites to a invisble one
            icon1.sprite = icons[19];
            icon2.sprite = icons[19];
            icon3.sprite = icons[19];
            // set bools to false
            part2 = false;
            slice = false;

        }
    }

    //Update ui runs three times to make the order taking not reveal the whole order so it stays in line with the npc showing their order in real time .
    public void UpdateUI()
    {
        //get location of the icon by comparing the name of the first drink to the list
        location = icons.FindIndex(icon => icon.name == notedrink1);
        //switch the sprite to the one at the index location in the icon list
        icon1.sprite = icons[location];
        //add the amount of shots into the npc order list text
        text.text = amount1.ToString();
        //only runs if the bool is true
        if (part2 == true)
        {
        //get location of the icon by comparing the name of the second drink to the list
        location = icons.FindIndex(icon => icon.name == notedrink2);
        //switch the sprite to the one at the index location in the icon list
        icon2.sprite = icons[location];
        //add the amount of shots into the npc order list text
        text.text = amount1.ToString() + amount2.ToString();
        }
        //only runs if the bool is correct
        if (slice == true)
        {
            //get location of the icon by comparing the name of the topping to the list
            location = icons.FindIndex(icon => icon.name == noteSlice);
            //switch the sprite to the one at the index location in the icon list
            icon3.sprite = icons[location];
            //add the amount of shots into the npc order list text
            text.text = amount1.ToString() + amount2.ToString() + slicenum.ToString();
        }
        
    } 
}
