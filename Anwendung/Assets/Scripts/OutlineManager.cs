using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class OutlineManager : MonoBehaviour
{
    [Header("Assign the duplicate objects with outline material(s) here")]
    [SerializeField] private GameObject[] outlineDuplicates;

    private int handTriggersInside = 0;
    private LineRenderer[] rayLineRenderers;

    void Awake()
    {
        ToggleOutlines(false); // make sure they're off at start
    }

    void OnTriggerEnter(Collider collision)
    {
        if (!collision.gameObject.name.ToLower().Contains("controller")) return;
        handTriggersInside++;
        ToggleOutlines(true);
    }

    void OnTriggerExit(Collider collision)
    {
        if (!collision.gameObject.name.ToLower().Contains("controller")) return;
        handTriggersInside--;
        ToggleOutlines(handTriggersInside > 0);
    }

    void ToggleOutlines(bool visible)
    {
        foreach (var outlineObject in outlineDuplicates)
        {
            if (outlineObject != null)
                outlineObject.SetActive(visible);
        }
    }
}
