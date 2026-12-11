
using UnityEngine;
using UnityEngine.InputSystem;

public class HandController : MonoBehaviour
{
    public float fixedZ = 0.924f;

    public float minZ = 0.1f;
    public float maxZ = 3f;
    //camera script
    public FPS fps;

    private Vector3 savedLocalPosition;

    void Start()
    {
        //saves the local position of the object relative to its parent
        savedLocalPosition = transform.localPosition;
        //saves the z position from the local position, where the hand intially starts in the scene
        fixedZ = savedLocalPosition.z;
    }

    //runs after other update functions in attached scripts
    void LateUpdate()
    {
        //read the x and y value of the mouse position and saves them
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        //creates a ray from the mouse position  from the camera
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        //gets the position of the ray at the distance of fixedZ
        Vector3 targetPosition = ray.GetPoint(fixedZ);

        //moves the hand to the target positon
        transform.position = targetPosition;

        //gets the horizontal and vertical values of the scroll of the mouse
        Vector2 scroll = Mouse.current.scroll.ReadValue();
        //changes the position of fixed z by adding scroll y value and the scrollspeed value from the game settings
        fixedZ += scroll.y * GameSettings.ScrollSpeed;
        //clamps the fixedz so that the player cant move the hand too far or too close to the camera
        fixedZ = Mathf.Clamp(fixedZ, minZ, maxZ);
    }
}
