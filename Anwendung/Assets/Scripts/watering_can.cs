using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class watering_can : MonoBehaviour
{
    [SerializeField] private ParticleSystem water;
    [SerializeField, Range(0f, 180f)] private float pourThreshold = 110f; // degrees
    private CapsuleCollider collisions;

    private AudioSource audioSrc;

    private bool isPouring = false;

    void Start () {
        audioSrc = GetComponent<AudioSource>();
        collisions = transform.GetChild(0).GetComponent<CapsuleCollider>();
        collisions.enabled = false;
        audioSrc.Stop();
        water.Stop();
    }

    void Update()
    {
        // Compare can's "up" with the world "down"
        float dot = Vector3.Dot(transform.up, Vector3.down);
        
        float thresholdDot = Mathf.Cos(pourThreshold * Mathf.Deg2Rad); // Convert angle to dot space

        // If dot is greater than threshold, it means it's pointing downward enough
        if (dot >= thresholdDot)
        {
            if (!isPouring)
            {
                water.Play();
                audioSrc.Play();
                isPouring = true;
            }
        }
        else
        {
            if (isPouring)
            {
                water.Stop();
                audioSrc.Stop();
                isPouring = false;
            }
        }

        collisions.enabled = isPouring;

        if (transform.localPosition.y < -10) {
            transform.localPosition += new Vector3 (-5.28f, 0.62f, 0f);
        }
    }
}
