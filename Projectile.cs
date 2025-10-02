using UnityEngine;

public class Projectile : MonoBehaviour
{

    public Vector3 targetPos;

    private AkAuxSendArray auxSendValues = new AkAuxSendArray();

    public string auxName;

    private void Start()
    {
        //Register game object in WWise
        AkSoundEngine.RegisterGameObj(gameObject);
    }

    private void Update()
    {
        //Set RTPC "ProjectileDistance" to the distance calculated in runtime from projectilePosition to its targetPosition (This is sent from the Gun script)
        AkSoundEngine.SetRTPCValue("ProjectileDistance", Vector3.Distance(transform.position, targetPos), gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {

        AkSoundEngine.StopAll(gameObject); //Stops projectile sound
        AkSoundEngine.PostEvent("Play_Fire", gameObject); //Play impact sound
        Destroy(gameObject);
    }
}