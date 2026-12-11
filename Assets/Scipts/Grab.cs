using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.Rendering;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.Audio;

public class PickupArea : MonoBehaviour
{
    public AudioSource pop;
    public JukeBox music;
    public Telephone pickup;
    public Notepad notes;
    public GameObject Shaker;
    public GameObject Glass;
    public Shaker shakersc;
    public Glass glasssc;
    public iCONS iconnow;
    private GameObject nearbyObject;
    private GameObject nearbyInteractble;
    private GameObject heldObject;
    public Transform holdPoint;
    public Transform pickupPoint;
    public GameObject PickupText;
    public float rotateSpeed = 150f;
    void Update()
    {
        //check if the player clicked the e key on their keyboard
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            //checks if a interactbel is nearby
            if (nearbyInteractble != null)
            {
                //checks what type of interactble
                if (nearbyInteractble.CompareTag("Phone"))
                {
                    pickup.PickUp();
                }
                else if (nearbyInteractble.CompareTag("JukeBox"))
                {
                    music.ChangeMusic();
                }
                else if (nearbyInteractble.CompareTag("Notepad"))
                {
                    notes.takeOrder();
                }

                return;
            }
            //checks if the player is holding and if there is something nearby/in the trigger
            if (heldObject == null && nearbyObject != null)
            {
                //play sound
                pop.Play();
                //the nearby object is now the held object
                heldObject = nearbyObject;
                if (nearbyObject == Shaker)
                {
                    //if the object is a shaker start the fucntion
                    shakersc.StartShaking();
                }
                if (nearbyObject == Glass)
                {
                    //if the object is a glass start the fucntion
                    glasssc.children();
                }
                Rigidbody rb = heldObject.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    rb.isKinematic = true;
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
                //sets the object as a child of the hold point
                //resets the rotation and positoin to be relative to its parents
                heldObject.transform.SetParent(holdPoint);
                heldObject.transform.localPosition = Vector3.zero;
                heldObject.transform.localRotation = Quaternion.identity;

                Debug.Log("Picked up " + heldObject.name);

            }

            // DROP
            //checks if there is a held object
            else if (heldObject != null)
            {
                // gets rid of the held object as a child
                heldObject.transform.SetParent(null);
                
                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
                
                if (rb != null)
                {
                    //reset the objects rigidbody
                    rb.isKinematic = false;
                }

                Debug.Log("Dropped " + heldObject.name);
                //resets bool abd heldobject var
                heldObject = null;
                shakersc.grabbed = false;
            }
        }
        //check if the player is holding something and if the a key was pressed
    if (Keyboard.current.aKey.isPressed && heldObject != null)
        {
            heldObject.transform.Rotate(Vector3.up, -rotateSpeed * Time.deltaTime);
        }
        //check if the player is holding something and if the d key was pressed
    if (Keyboard.current.dKey.isPressed && heldObject != null)
        {
            heldObject.transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        }       
    }

    private void OnTriggerEnter(Collider other)
    {
        //check if the object enteringt he trigger has the grab
        if (other.CompareTag("Grab"))
        {
            nearbyObject = other.gameObject;
            iconnow.Drink = nearbyObject.name;
            iconnow.ChangeIcon();
            PickupText.gameObject.SetActive(true);
        }
        //check if the object enteringt he trigger has the phone, notepad or jukebox
        if (other.CompareTag("Phone")|| other.CompareTag("Notepad")|| other.CompareTag("JukeBox"))
        {
            //the interactble var is set to the  object in the trigger 
             nearbyInteractble = other.gameObject;
             //the interact ui is active
             PickupText.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == nearbyObject)
        {
            //resets var
            nearbyObject = null;
            nearbyInteractble = null;
            //the interact ui is deactivated
            PickupText.gameObject.SetActive(false);
            iconnow.Empty();
            
        }
        if (other.gameObject == nearbyInteractble)
        {
            //the interact ui is deactivated
            PickupText.gameObject.SetActive(false);        
        }
    }
}