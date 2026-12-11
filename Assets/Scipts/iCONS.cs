using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.Rendering;
using System.Collections.Generic;
using Unity.VisualScripting;

public class iCONS : MonoBehaviour
{
    //list of the icons sprites
    public List<Sprite> icons = new List<Sprite>();
    public string Drink;
    private Image iconImage;
    private int location ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        iconImage = GetComponent<Image>();
    }
    public void ChangeIcon()
    {
        //checks if the drink "nearest object to the hand " isnt the shaker, glass or nothing
        if (Drink != "Shaker" && Drink != "Glass" && Drink != "null" )
        {
            //gets the location of the icon in the list by searching by the name of the drink
            location = icons.FindIndex(icon => icon.name == Drink);
            //debujg line to see if it works
            print(location);
            //change the sprite of the image to the icon at the index location in the list of icons
            iconImage.sprite = icons[location];
        }
    }

    // Update is called once per frame
    public void Empty()
    {
        //only called if there isnt anything near the hand and sets the icon to a invisible one
        iconImage.sprite = icons[19];
    }
}
