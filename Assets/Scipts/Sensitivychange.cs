using UnityEngine;

public class Sensitivitychange : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
 public void SetSpeed(float value)
    {
        //sets the value of the sensitivity to the value of the slider
        GameSettings.SensitivitySpeed = value;
    }
}