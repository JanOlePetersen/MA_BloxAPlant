using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Water_Space_Manager : MonoBehaviour
{
    public float watered = 0;
    public float watering_speed = 0.5f;

    public bool watering = false;
    public bool space = true;

    private int beetCollisions = 0; // Zählt wie viele Beete gleichzeitig kollidieren

    void Update()
    {
        if (watering && watered <= 1f) {
            watered += Time.deltaTime * watering_speed;
        }
    }

    void OnTriggerEnter(Collider collision) {
        if (collision.name == "stick" && watered < 1f) {
            watering = true;
        }
    }

    void OnTriggerExit(Collider collision) {
        if (collision.name == "stick") {
            watering = false;
        }
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.name == "Beet") {
            beetCollisions++;
            space = false;
        }
    }

    void OnCollisionExit(Collision collision) {
        if (collision.gameObject.name == "Beet") {
            beetCollisions = Mathf.Max(0, beetCollisions - 1);
            if (beetCollisions == 0) {
                space = true;
            }
        }
    }
}
