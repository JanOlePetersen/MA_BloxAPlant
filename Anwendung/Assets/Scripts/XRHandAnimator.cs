using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRHandAnimator : MonoBehaviour
{
    [HideInInspector] public Animator handAnimator;
    [HideInInspector] public ActionBasedController xrController;

    [Header("Animator Parameter Names")]
    public string gripParameter = "Grip";
    public string triggerParameter = "Trigger";

    [Header("Smooth Settings")]
    public float smoothTime = 0.1f;

    private float currentGrip;
    private float currentTrigger;
    private float gripVelocity;
    private float triggerVelocity;

    void Awake()
    {
        if (xrController == null)
            xrController = GetComponentInParent<ActionBasedController>();

        if (handAnimator == null)
            handAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        if (xrController == null || handAnimator == null) return;

        float gripTarget = xrController.selectAction.action?.ReadValue<float>() ?? 0f;
        float triggerTarget = xrController.activateAction.action?.ReadValue<float>() ?? 0f;

        currentGrip = Mathf.SmoothDamp(currentGrip, gripTarget, ref gripVelocity, smoothTime);
        currentTrigger = Mathf.SmoothDamp(currentTrigger, triggerTarget, ref triggerVelocity, smoothTime);

        handAnimator.SetFloat(gripParameter, currentGrip);
        handAnimator.SetFloat(triggerParameter, currentTrigger);
    }
}
