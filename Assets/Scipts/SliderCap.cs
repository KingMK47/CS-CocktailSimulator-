
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderCap : MonoBehaviour
{
    public Shaker shaker;
    public TMP_Text valueText;
    public Slider Capacity;
    bool setColour = false;
    public Image fillImage;

    void Start()
    {

    }
    public void OnSliderChanged(float value)
    {
        //whenever the slider is changed add the value of it to the slider
        valueText.text = value.ToString("0") + "%";
    }
    void Update()
    {
        //calls update progress
        UpdatedProgress();
    }
    public void UpdatedProgress()
    {
        //checks if the shaker and slider game objects variables are empty
        if (shaker == null || Capacity == null)
            return;
        //sets the slider value to the shaker capacity value
        Capacity.value = shaker.Capacity;
        //checks if the text is attached
        if (valueText != null)
        //updates the text to the capcity value plus a precetage sign
            valueText.text = shaker.Capacity + "%";
        //once the capcity is more than 10 and the colour of it isnt set 
        if (Capacity.value > 10 && setColour == false)
        {
            //set the image/slider fill to a random color
            fillImage.color = Random.ColorHSV();
            //set boolean to true
            setColour = true;
        }
        //chekcs if the capacity is empty/0 and a color has been set
        if (Capacity.value == 0 && setColour == true)
        {
            //set boolean to false
            setColour = false;
        }
    }
}
