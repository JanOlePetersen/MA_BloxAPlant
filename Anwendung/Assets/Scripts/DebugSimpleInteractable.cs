using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class DebugSimpleInteractable : MonoBehaviour
{
    XRSimpleInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();

        // Debug-Events anhängen
        interactable.hoverEntered.AddListener((args) =>
            Debug.Log($"{name}: Hover Entered by {args.interactorObject}"));
        interactable.hoverExited.AddListener((args) =>
            Debug.Log($"{name}: Hover Exited by {args.interactorObject}"));
        interactable.selectEntered.AddListener((args) =>
            Debug.Log($"{name}: Selected by {args.interactorObject}"));
        interactable.selectExited.AddListener((args) =>
            Debug.Log($"{name}: Deselected by {args.interactorObject}"));
    }

    void Start()
    {
        if (interactable.interactionManager != null)
            Debug.Log($"{name} ist registriert bei {interactable.interactionManager.name}");
        else
            Debug.LogWarning($"{name} ist NICHT beim Interaction Manager registriert!");
    }
}
