using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSet : MonoBehaviour
{
    private Canvas c;
    void Awake()
    {
        c = GetComponent<Canvas>();
        c.worldCamera = GameObject.Find("VR Camera").GetComponent<Camera>();
    }
}
