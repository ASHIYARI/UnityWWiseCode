using NUnit;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FMCReverbZone : MonoBehaviour
{

    public List<AkBank> affectedAkObj; //This is just used to only call methods on objects that aren't already affected.
    private AkAuxSendArray auxSendValues = new AkAuxSendArray();

    [Range(0.0f, 1.0f)]
    public float sendVolume = 1.0f; //The strength of the reverb send. Writeable in inspector

    private string auxName; //The auxName that should be searched to find the busID. Written in inspector

    public string ambienceName; //The type of ambience that should be sent to the ambienceRing script, detailing which events to play.

    private GameObject ambienceRing; //Reference to ambienceRing, which follows player's position

    [SerializeField] public allBusNames reverbType = new allBusNames();


    private void Start()
    {
       // auxName = myDropDown.ToString();
        uint busID = AkSoundEngine.GetIDFromString(reverbType.ToString()); //Bus ID of Reverb
        auxSendValues.Add(busID, sendVolume); //Adds the reverb bus to auxSendValues, with a sendVolume writeable in the inspector

        if (ambienceRing == null)
        {
            ambienceRing = AmbienceRing.Instance.gameObject; //If ambience ring hasn't been specified, find object.
        }
    }

    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<AkBank>() != null) //If gameobject that entered reverbZone has AkBank. Not sure if AkBank is the best thing to look for, maybe AkGameObj is better!
        {
            if (!affectedAkObj.Contains(other.gameObject.GetComponent<AkBank>())) //If it's not already being affected. Checks after bank, which works for my purposes but should probably by AkGameOBJ
            {
                affectedAkObj.Add(other.gameObject.GetComponent<AkBank>());
                AkSoundEngine.SetGameObjectAuxSendValues(other.gameObject, auxSendValues, 1); //Add the reverb bus to this gameobject

            }
        }

        if (other.gameObject.CompareTag("Player"))
        {
            ambienceRing.GetComponent<AmbienceRing>().SpawnPrefabsInRing(ambienceName); //If player entered, call method that's inside the ring to replace the current ambiences playing
        }
    }
   

    
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<AkBank>() != null)
        {
            affectedAkObj.Remove(other.gameObject.GetComponent<AkBank>()); //Remove it from affectedBanks
            AkSoundEngine.SetGameObjectAuxSendValues(other.gameObject, auxSendValues, 0); //The zero removes all room bus sends from game object
        }

        if (other.gameObject.CompareTag("Player"))
        {
            ambienceRing.GetComponent<AmbienceRing>().SpawnPrefabsInRing("Outside"); //Return ambience ring to "outside" state
        }
    }

    private void Update()
    {
        for(int i = 0; i < affectedAkObj.Count; i++)
        {
            if(affectedAkObj[i] == null)
            {
                affectedAkObj.RemoveAt(i); //If objects are destroyed inside zone, they never exit and are therefore null objects in the list. This method checks for objects that are missing and delete them.
            }
        }

    }

    public enum allBusNames // Add the name of the reverb in WWise here to appear in the dropdown.
    {
        BigRoom,
        HangarReverb,
        SmallRoom,
        ToweringCorridor,
    };

}


