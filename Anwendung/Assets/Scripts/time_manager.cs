using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class time_manager : MonoBehaviour
{
    public int day = 0;
    private bool dayChange = false;
    private float dayChangeProgress = 0.0f;

    [SerializeField] private float length = 15.0f;

    [SerializeField] GameObject night_orb;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] TextMeshProUGUI sleep_info;
    // Start is called before the first frame update
    void Start()
    {
        text.text = "Tag: " + day;
    }

    // Update is called once per frame
    void Update()
    {
        if (dayChange && dayChangeProgress < 1.5f && length >= 0) {
            dayChangeProgress += Time.deltaTime;
            Color color = night_orb.GetComponent<Renderer>().material.color;
            color.a = Mathf.Min(1, dayChangeProgress);
            night_orb.GetComponent<Renderer>().material.color = color;
        } else if (dayChangeProgress > 0f && dayChangeProgress > 0f) {
            dayChange = false;
            dayChangeProgress -= Time.deltaTime;
            length = 15;
            Color color = night_orb.GetComponent<Renderer>().material.color;
            color.a = Mathf.Min(1, dayChangeProgress);
            night_orb.GetComponent<Renderer>().material.color = color;
        }
        if (dayChangeProgress < 0f) dayChangeProgress = 0f;

        if (length > 0) {
            length -= Time.deltaTime;
            sleep_info.text = "Kann in\n" + (int)(length) + "s \nSchlafen.";
        } else {
            length = 0;
            sleep_info.text = "Schlafen\nmöglich.";
        }
        
    }

    public void newDay() {
        if (length > 0 || dayChange) return;
        day += 1;
        dayChange = true;
        text.text = "Tag: " + day;
    }

    public void OnTriggerEnter (Collider collision) {
        if ((collision.name.ToLower().Contains("hand") || collision.name.ToLower().Contains("controller"))) {
            newDay();
        }
    }
}
