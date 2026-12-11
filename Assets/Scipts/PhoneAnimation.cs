using UnityEngine;
using DG.Tweening;
using UnityEngine.UIElements;

public class PhoneAnimation : MonoBehaviour
{
    Vector3 originalPosition;
    Sequence rotationSequence;
    void Start()
    {
        originalPosition  = transform.localPosition;
    }
    public void PhoneJiggle()
    {
        //kills the sequence at the start incase its running
        rotationSequence?.Kill();
        //creates a new sequence
        rotationSequence = DOTween.Sequence();
        //moves the phone up in .1 seconds
        transform.DOLocalMove(new Vector3(0, 1.1f, -0.51f),0.1f);
        //appends each animation after each other to move the phones rotation to make it look like its moving around because of the ring
        rotationSequence.Append(transform.DOLocalRotate(new Vector3(-101.38f, 62.857f, -56.73499f),0.1f));
        rotationSequence.Append(transform.DOLocalRotate(new Vector3(-90f, 0, 0),0.1f));
        rotationSequence.Append(transform.DOLocalRotate(new Vector3(-68.723f, 64.093f, -64.093f),0.1f));
        rotationSequence.Append(transform.DOLocalRotate(new Vector3(-90f, 0, 0),0.1f));
        //repeats the sequence forever until the sequence is killed starting from line 22 to line 26
        rotationSequence.SetLoops(-1);
    }

    // Update is called once per frame
    public void PhoneStop()
    {
        //stop/kill the sequence loop
        rotationSequence?.Kill();
        //move the phone to its original position
        transform.DOLocalMove(originalPosition, 1);
        //move the phone back to its original rotation
        transform.DOLocalRotate(new Vector3(-90f, 0, 0),1);
    }
}
