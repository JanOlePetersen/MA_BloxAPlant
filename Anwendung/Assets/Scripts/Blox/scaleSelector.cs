using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class scaleSelector : MonoBehaviour
{

    [SerializeField] private GameObject target;
    [SerializeField] private SelectionActivation selection;

    [SerializeField] private scaleSelector[] other_scales;
    [SerializeField] private GameObject outline;
    private Color selected = new Color (1, 1, 0, 1);
    private Color de_selected = new Color (1, 1, 1, 1);
    [SerializeField] private bool setAtStart = true;
    [SerializeField] private bool setAsActive = false;

    void Start () {
        if ((transform.localScale.x == .1f && setAtStart) || setAsActive) SetScaleTo();
    }
    public void OnTriggerEnter(Collider collision)
    {
        if (!collision.gameObject.name.ToLower().Contains("hand") && !collision.gameObject.name.ToLower().Contains("controller"))
            return;

        SetScaleTo();
        XRNode handNode = DetermineHandNode(collision.gameObject.name.ToLower());
        SendHapticPulse(handNode, 0.5f, 0.15f);
    }

    private void SetScaleTo() {
        if (target.GetComponent<blox.Blox>() != null)
        {
            if (target.GetComponent<blox.ColorableBlox>()) {
                target.GetComponent<blox.ColorableBlox>().SetScale(this.gameObject.transform.localScale.x);
            } else target.GetComponent<blox.Blox>().SetScale(this.gameObject.transform.localScale.x);
            SetSelectedColor(true);
            target.GetComponent<blox.Blox>().ResetCounter();
            selection.ResetCounter();
        }
    }

    XRNode DetermineHandNode(string objectName)
    {
        if (objectName.Contains("left")) return XRNode.LeftHand;
        if (objectName.Contains("right")) return XRNode.RightHand;
        return XRNode.HardwareTracker;
    }

    private void SendHapticPulse(XRNode handNode, float amplitude, float duration)
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(handNode);
        if (device.isValid)
        {
            device.SendHapticImpulse(0, amplitude, duration);
        }
    }

    public void RayInteractor () {
        SetScaleTo();
    }

    public void SetSelectedColor(bool is_selected) {
        if (is_selected) {
            foreach (scaleSelector other in other_scales) other.SetSelectedColor(!is_selected);
            GetComponent<MeshRenderer>().material.color = selected;
            outline.transform.GetComponent<MeshRenderer>().material.color = selected;
        } else {
            GetComponent<MeshRenderer>().material.color = de_selected;
            outline.transform.GetComponent<MeshRenderer>().material.color = de_selected;
        }
    }
}
