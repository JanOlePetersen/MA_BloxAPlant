using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class colorSelector : MonoBehaviour
{

    [SerializeField] private GameObject target;
    [SerializeField] private SelectionActivation selection;


    public void OnTriggerEnter(Collider collision)
    {
        if (!collision.gameObject.name.ToLower().Contains("hand") && !collision.gameObject.name.ToLower().Contains("controller"))
            return;

        SetColorTo();
        XRNode handNode = DetermineHandNode(collision.gameObject.name.ToLower());
        SendHapticPulse(handNode, 0.5f, 0.15f);
    }

    private void SetColorTo() {
        if (target.GetComponent<blox.Blox>().plantGameObject.GetComponent<flower>() != null)
        {
            target.GetComponent<blox.ColorableBlox>().SetColor(this.gameObject.GetComponent<MeshRenderer>().material.color);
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
        SetColorTo();
    }
}
