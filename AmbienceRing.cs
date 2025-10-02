using AK.Wwise;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AmbienceRing : MonoBehaviour
{
    //Singleton Stuff
    public static AmbienceRing _instance;

    public static AmbienceRing Instance { get { return _instance; } }


    public GameObject playerCapsule;

    [Header("Ambience Ring Settings")]
    public GameObject nuggetPrefab;
    public List<GameObject> nuggetsInAction;

    public float radius = 1f;

    // Update is called once per frame

    [SerializeField] public List<AK.Wwise.Event> cityEvents; //The events placed in the ambienceRing for City

    [SerializeField] public List<AK.Wwise.Event> factoryEvents; 

    [SerializeField] public List<AK.Wwise.Event> outsideEvents;


    [SerializeField] public List<AK.Wwise.Event> currentEvents;

    public string currentAmbience = "Outside"; //Set by FMCReverbZone when entering. The starting value in inspector is the one it starts off as.

    public float yOffset = 1.75f; //The offset for Y for the whole ring
    public int fadeoutTime = 3;

    private void Start()
    {
        SpawnPrefabsInRing(currentAmbience);
        fadeoutTime *= 1000; //Multiplies the fadeoutTime with 1000 to get seconds instead of milliseconds
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }
    }

    private void Update()
    {

        if (playerCapsule != null)
        {
            transform.position = playerCapsule.transform.position; //The position follows the player through code, since it cannot be a child of the player for rotation purposes.
        }
        else { Debug.LogWarning("Player Capsule is not assigned to the AmbienceRing!"); }
    }

    public void SpawnPrefabsInRing(string currentAmbience)
    {
        if (currentAmbience == null)
        {
            Debug.LogWarning("Current Ambience is not specified!");
            return;
        }

        if (nuggetPrefab == null || playerCapsule == null)
        {
            Debug.LogWarning("Nugget Prefab or playerCapsule not assigned.");
            return;
        }


        StopAndClearAllNuggets(); //Removes all Nugget GameObjects and Stops their events with a fadeout.

        
        switch (currentAmbience) //Assigns currentEvents to the appropriate ambience sent by the FMCReverbZone
        {
            case "City":
                currentEvents = cityEvents;
                break;

            case "Factory":
                currentEvents = factoryEvents;
                break;

            case "Outside":
                currentEvents = outsideEvents;
                break;
        }
        

        float numberOfNuggets = currentEvents.Count; //Counts the nuggets that should be spawned based off the currentEvents size

        float angleStep = 360f / numberOfNuggets; //Calculates the angleStep based off the amount of nuggets

        for (int i = 0; i < numberOfNuggets; i++)
        {

            float angle = i * angleStep * Mathf.Deg2Rad; //Finds the next angle in the circle 
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius; //Details the offset for spawning the point from the player's point
            Vector3 spawnPosition = playerCapsule.transform.position + offset;
            spawnPosition.y += yOffset; //Adds an offset vertically

            //GameObject currentNugget = Instantiate(nuggetPrefab, spawnPosition, Quaternion.identity);
            GameObject currentNugget = Instantiate(nuggetPrefab, spawnPosition, Quaternion.identity, gameObject.transform); //Instantiates the nugget with the calculated position as a child of AmbienceRing
            currentNugget.AddComponent<AkGameObj>(); //Add a AkGameOBJ to automatically register it
            nuggetsInAction.Add(currentNugget); //Add it to nuggets in action

            AkSoundEngine.PostEvent(currentEvents[i].Name, AkSoundEngine.GetAkGameObjectID(currentNugget)); //Play the event selected in the iteration on this current nugget

        }
    }

    void StopAndClearAllNuggets()
    {
        for (int i = 0; i < nuggetsInAction.Count; i++) //Iterate through all nuggets
        {
            uint[] playingIds = new uint[1]; //Necessary to stop posted events
            uint count = 1; //Necessary to stop posted events

            AkSoundEngine.GetPlayingIDsFromGameObject(nuggetsInAction[i].gameObject, ref count, playingIds); //Necessary to stop posted events
            AkSoundEngine.StopPlayingID(playingIds[0], fadeoutTime); //Stops event on this nugget with 3 seconds fade out timer

            Destroy(nuggetsInAction[i]);

        }
    }

}
