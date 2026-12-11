

using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
public class Telephone : MonoBehaviour
{
    public AudioSource ring;
    public AudioSource hangUpSource;
    public AudioClip hangUpSound;
    public PhoneAnimation  Telephones;
    public NpcSPawner NPC;
    public bool ServedNPC = false;
    public GameObject Bubble;
    public SpriteRenderer BubbleRend;
    public bool tutFinished = false;
    public TMP_Text hello;

    float timer;
    bool isRinging = false;

    void Start()
    {
        //start the tutorial
        StartCoroutine(Tutdialogue());
    }
    public IEnumerator Tutdialogue()
    {
        //play ring and animation
        ring.Play();
        Telephones.PhoneJiggle();
        // wait 6 second before continuing
        yield return new WaitForSeconds(6f);
        //stop ring and animation
        ring.Stop();
        Telephones.PhoneStop();
        //activate the speech bubble
        Bubble.SetActive(true);
        //these next few lines update the text of the phone on the speech bubble and change in after a few second depending on how long the text is,there are space bars in between 
        // the text as it puts the text in a better position as each change make the position weird and out of the speech bubble so adding the spaces make it more readble
        hello.text = "                               Welcome to your first and only day of serving drinks for an eternity!";
        yield return new WaitForSeconds(4f);
        hello.text = "                                       Use your hand by scrolling to move it closer and further away";
        yield return new WaitForSeconds(4f);
        NPC.TutNPC();
        hello.text = "                                              Take orders by clicking on the notepad.";
        yield return new WaitForSeconds(4f);
        hello.text = "                                        Pick up bottles using E.";
        yield return new WaitForSeconds(4f);
        hello.text = "                                        Tilt the bottle into the shaker using A/D in their respective directions.";
        yield return new WaitForSeconds(7f);
        hello.text = "Once filled, shake the shaker by moving your mouse around, then pour the drink into the glass.";
        yield return new WaitForSeconds(7f);
        hello.text = "                                   Serve the drink by holding the glass and placing it down on the red cloth.";
        yield return new WaitForSeconds(7f);
        hello.text = "If the order is wrong, you can throw out the one you have into the bin to start fresh";
        yield return new WaitForSeconds(5f);
        hello.text = "Customers may sometimes request lemons or oranges, bring them near the glass to add them.";
        yield return new WaitForSeconds(7f);
        hello.text = "Play music on the jukebox or, hang up the phone on prank calls by clicking on them.";
        yield return new WaitForSeconds(7f);
        //destroy the speech bubble and text objects
        Destroy(hello.gameObject);
        Destroy(Bubble);
        //pick up the phone
        PickUp();
        yield return new WaitForSeconds(3f);
        // set the loop of the ring as true
        ring.loop = true;
        //set the timer
        timer = Random.Range(40f, 60f);
        //tut finished boolean is set to true
        tutFinished = true;
        //stop the ring, sometimes the ring plays again after the tutorial is done so fixes the issue 
        ring.Stop();
    }
    void Update()
    {
        //if the phone is ringing dont check the rest
        if (isRinging) return;
        //update the timer to go down
        timer -= Time.deltaTime;
        //once timer reaches zero and the tutorial is finished
        if (timer <= 0 && tutFinished == true)
        {
            //ringing is set to true
            isRinging = true;
            //play ring
            ring.Play();
            //play animtion
            Telephones.PhoneJiggle();
        }
    }

    public void PickUp()
    {
        //stops if the phone is not ringing
        if (!isRinging) return;
        //stop the animation
        Telephones.PhoneStop();
        //set the boolean isringing and value of the aduio loop to false
        isRinging = false;
        //stop the audio
        ring.Stop();
        ring.loop = false;
        //play the hangup audio
        hangUpSource.Play();
        //set the timer
        timer = Random.Range(40f, 60f);
        Debug.Log("Phone picked up. Next ring in: " + timer);
    }
}
