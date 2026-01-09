using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRBaseInteractable))]
public class XRButtonEvent : MonoBehaviour
{
    public UnityEvent onClick;

    private XRBaseInteractable interactable;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();

        interactable.selectEntered.AddListener(OnPressed);
        interactable.activated.AddListener(OnActivated);
    }

    private void OnPressed(SelectEnterEventArgs args)
    {
        onClick?.Invoke();
    }

    private void OnActivated(ActivateEventArgs args)
    {
        onClick?.Invoke();
    }

    private void OnDestroy()
    {
        interactable.selectEntered.RemoveListener(OnPressed);
        interactable.activated.RemoveListener(OnActivated);
    }
}
