using UnityEngine;

public class ScrollSpeed : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
 public void SetSpeed(float value)
    {
        //sets the scroll speed value to the value of the slider
        GameSettings.ScrollSpeed = value;
    }
}
