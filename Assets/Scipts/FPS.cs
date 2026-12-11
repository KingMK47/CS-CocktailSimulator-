
using UnityEngine;
using UnityEngine.InputSystem;

public class FPS : MonoBehaviour
{

    public bool isRotating = false;

    private float xRotation = 0f;

    void Update()
    {
        //checks if right click is pressed
        if (Mouse.current.rightButton.isPressed)
        {
            //mousemovement is equal to the mouse movement eahc frame
            Vector2 mouseMovement = Mouse.current.delta.ReadValue();
            //the horizontal movement is equal to the x of the mouse movement times the sensitvity speed from the global game settings
            float mouseX = mouseMovement.x * GameSettings.SensitivitySpeed;
            //the vertical movement is equal to the x of the mouse movement times the sensitvity speed from the global game settings
            float mouseY = mouseMovement.y * GameSettings.SensitivitySpeed;

            //x rotation is the invert of mouse y
            xRotation -= mouseY;
            //clamps the vertical angle of the camera so it doesnt flip
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            //rotates the camrera on the x axis
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            //rotates the players body around the y axis horizontally
            transform.parent.Rotate(Vector3.up * mouseX);
        }
    }
}
