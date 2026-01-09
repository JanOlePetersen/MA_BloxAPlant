using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using blox;

public class ChangePlantPosition : MonoBehaviour
{
    public bool is_carrying = false;
    public float cooldown = 0;
    [SerializeField] private GameObject plantSpot;
    private GameObject carryObject;         //!TODO object moves while changing positioning
    private GameObject carryObject_beet;

    private Transform hmd_loaction;

    private Rigidbody rb;

    private AudioSource audioSrc;
    [SerializeField] private AudioClip plantSound;

    void Start() {
        audioSrc = GetComponent<AudioSource>();
        audioSrc.Stop();
        hmd_loaction = GameObject.Find("VR Camera").transform; //for rotatoin of plant (carryObject)
        rb = GetComponent<Rigidbody>(); // to ensure collisions with ground
    }

    void Update () {
        if (cooldown > 0) { // dont pick up automatically the same Plant/Object
            cooldown -= Time.deltaTime;
        }

        if (is_carrying) {
            carryObject_beet.transform.localPosition = new Vector3(-0.04231642f, 0, -0.03826684f);
            carryObject_beet.transform.localRotation = Quaternion.Euler(0, 60, 0);
        }

        if (transform.localPosition.y < -10) {
            transform.localPosition += new Vector3 (-5.35f, 1.2f, 0.5f);
        }
    }

    void OnCollisionEnter(Collision collision){
        if (collision.gameObject.name == "Beet" && cooldown <= 0 && !is_carrying){
            Carry(true, collision);
        }

        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") && is_carrying) {
            Carry(false, collision);
        }

    }

    void Carry (bool carry, Collision collision) {
        is_carrying = carry;
        if (carry) {
            audioSrc.PlayOneShot(plantSound);
            carryObject_beet = collision.gameObject;
            carryObject = carryObject_beet.transform.parent.parent.gameObject;
            carryObject.transform.SetParent(plantSpot.transform);
            carryObject.transform.localPosition = Vector3.zero;
            carryObject.transform.localRotation = Quaternion.identity;
            carryObject.transform.localScale /= 10f;
            rb.isKinematic = false; // to ensure collisions with ground
        } else {
            ReplantObject(collision);
        }
    }

    void ReplantObject(Collision collision){
        cooldown = 1f;
        audioSrc.PlayOneShot(plantSound);
        
        //set new Position
        Vector3 contactPoint = collision.GetContact(0).point;
        carryObject.transform.position = contactPoint;

        carryObject.transform.localScale *= 10f;
        Vector3 pos = transform.position;
        pos.y += 0.1f;
        transform.position = pos;

        //rotate correctly
        Vector3 directionToPlayer = hmd_loaction.position - carryObject.transform.position;
        directionToPlayer.y = 0f;

        if (directionToPlayer.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
            carryObject.transform.rotation = targetRotation;//!TODO rotaion not correct
        }

        carryObject_beet.transform.localPosition = new Vector3(-0.04231642f, 0, -0.03826684f);
        carryObject_beet.transform.localRotation = Quaternion.Euler(0, 60, 0);

        rb.isKinematic = false; // to ensure collisions with ground
        carryObject.transform.SetParent(null);
        carryObject.GetComponent<Grow>().lightLevel = carryObject.GetComponent<Grow>().SampleLightAtPosition(carryObject.transform.position);
    }
}
