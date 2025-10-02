using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FMCOcclusion : MonoBehaviour
{

    private float occlusionAmount; //The value sent to WWises Obstruction and Occlusion method

    public float occlusionMultiplier = 0.05f; //Adjustable by user in inspector. How much occlusion should be added per distance.

    [SerializeField] private Transform playerCameraPos;  // Target to raycast toward. In this case, the player
    public float maxDistance = 100f; //Limit raycast distance for optimization

    public RaycastHit[] hitsFromAudioToPlayer; //The hits generated from sending a raycast from audio source to player
    public RaycastHit[] hitsFromPlayerToAudio; //The hist generated from sending a raycasr from player to audio source.

    private void Start()
    {
        AkSoundEngine.RegisterGameObj(gameObject);

        if (playerCameraPos == null)
        {
            playerCameraPos = Camera.main.gameObject.transform;
        }
    }

    private void Update()
    {
        float occlusionAmount = CalculateOcclusion(transform.position, playerCameraPos.position);
        AkSoundEngine.SetObjectObstructionAndOcclusion(gameObject, Camera.main.gameObject, occlusionAmount, occlusionAmount);

    }

    private float CalculateOcclusion(Vector3 startPos, Vector3 endPos)
    {
        Vector3 direction = (endPos - startPos).normalized;
        float distance = Vector3.Distance(startPos, endPos);
        Ray ray = new Ray(startPos, direction);

        RaycastHit[] hits = Physics.RaycastAll(ray, distance);

        float totalThickness = 0f;

        foreach (var hit in hits)
        {
            if (hit.collider.CompareTag("Player") || hit.collider.isTrigger) //Ignore player and triggers
                continue;

            // Get entry and exit points by casting two rays in both directions
            Vector3 entryPoint = hit.point;

            // Reverse ray to get exit point (approximate)
            Vector3 reverseDirection = -direction;
            Ray reverseRay = new Ray(endPos, reverseDirection);

            RaycastHit[] reverseHits = Physics.RaycastAll(reverseRay, distance);
            RaycastHit? matchingHit = null;

            foreach (var rhit in reverseHits)
            {
                if (rhit.collider == hit.collider)
                {
                    matchingHit = rhit;
                    break;
                }
            }

            if (matchingHit.HasValue)
            {
                float thickness = Vector3.Distance(entryPoint, matchingHit.Value.point);
                totalThickness += thickness;
                Debug.DrawLine(entryPoint, matchingHit.Value.point, Color.red);
            }
        }
        return totalThickness * occlusionMultiplier;
    }
}
