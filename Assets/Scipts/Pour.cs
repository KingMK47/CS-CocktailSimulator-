using UnityEngine;

public class Pour : MonoBehaviour
{

    bool Pouring = false;
    public AudioSource pourings;
    public Transform raycastPoint;
    public string bottleLiquid = "Null";
    public ParticleSystem PourStream;
    public float pourInterval = 0.75f;
    private float pourTimer = 0f;
    void Update()
    {
        // calculates if  raycast is pointing down and if so allows the bottle to "pour", this also stores the particle effect's main module in a variable allowing to control it.
        float dot = Vector3.Dot(raycastPoint.forward, Vector3.down);
        var main = PourStream.main;
        if (dot > 0.7f)
        {
            Pouring = true;
        }
        else
        {
            Pouring = false;
        }
        if (Pouring)
        {
            main.loop = true;
            //checks if the audio source and particle effect is not playing and if so plays them
            if (!PourStream.isPlaying)
                PourStream.Play();


            if (!pourings.isPlaying)
                pourings.Play();

        }
        else
        {
            main.loop = false;
             //checks if the audio source and particle effect is  playing and if so stops them
            if (PourStream.isPlaying)
                PourStream.Stop();

            if (pourings.isPlaying)
                pourings.Stop();

        }
        //Debug.Log("Bottle Pouring: " + Pouring);
        // RAYCAST
        Ray ray = new Ray(raycastPoint.position, raycastPoint.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            GameObject hitObject = hit.transform.gameObject;


            // CHECK IF IT IS A FILL OBJECT AND WE ARE POURING
            if (hit.collider.CompareTag("Fill") && Pouring)
            {
                Debug.Log("BottleHit: " + hitObject.name);
                pourTimer += Time.deltaTime;
                print(pourTimer);
                if (pourTimer >= pourInterval)
                {
                    //the bottles can only hit the shaker and these lines give the shaker script int value capacity +10 once the interval is met, and then stops if its full(100)
                    Shaker Fill = hit.collider.GetComponent<Shaker>();

                    if (Fill.Capacity < 100)
                    { 
                        Fill.Capacity += 10;
                        if (Fill.Capacity > 100)
                        {
                            Fill.Capacity = 100;
                        }
                        Fill.SLiquid.Add(bottleLiquid);
                        Debug.Log("Capacity: " + Fill.Capacity);
                        pourTimer = 0f;
                    
                    }
                }
            }
            else
            {
                pourTimer = 0f;
            }
        }
        //debug to see raycast in scene
        Debug.DrawRay(
            raycastPoint.position,
            raycastPoint.forward * 10f,
            Color.red
        );
    }
}