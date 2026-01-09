using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class amountSelector : MonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private int amount;
    [SerializeField] private SelectionActivation selection;
    [SerializeField] private amountSelector[] other_amounts;
    [SerializeField] private GameObject outline;
    private Color selected = new Color (1, 1, 0, 1);
    private Color de_selected = new Color (1, 1, 1, 1);
    [SerializeField] private bool setAtStart = true;
    [SerializeField] private bool setAsActive = false;

    void Start () {
        if ((amount == 3 && setAtStart) || setAsActive) SetSelectedColor(true);
    }

    public void OnTriggerEnter(Collider collision)
    {
        if (!collision.gameObject.name.ToLower().Contains("hand") && !collision.gameObject.name.ToLower().Contains("controller"))
            return;

        SetAmountTo();
        XRNode handNode = DetermineHandNode(collision.gameObject.name.ToLower());
        SendHapticPulse(handNode, 0.5f, 0.15f);
    }

    private void SetAmountTo() {
        if (target.GetComponent<blox.Blox>().plantGameObject.GetComponent<flower>() != null)
        {
            SetSelectedColor(true);
            target.GetComponent<blox.ColorableBlox>().SetAmount(amount);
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
        SetAmountTo();
    }

    public void SetSelectedColor(bool is_selected) {
        if (is_selected) {
            foreach (amountSelector other in other_amounts) other.SetSelectedColor(!is_selected);
            GetComponent<MeshRenderer>().material.color = selected;
            outline.transform.GetComponent<MeshRenderer>().material.color = selected;
        } else {
            GetComponent<MeshRenderer>().material.color = de_selected;
            outline.transform.GetComponent<MeshRenderer>().material.color = de_selected;
        }
    }
}
