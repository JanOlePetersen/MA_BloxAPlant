using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using blox;

public class SelectionActivation : MonoBehaviour
{
    [SerializeField] private GameObject selection;
    [SerializeField] private Blox parent;
    public SelectionActivation[] others;
    [HideInInspector] public bool anyOtherActive = false;
    [HideInInspector] public bool selfActive = false;

    private Dictionary<GameObject, Vector3> fixedPositions = new Dictionary<GameObject, Vector3>();
    private Dictionary<GameObject, Quaternion> fixedRotations = new Dictionary<GameObject, Quaternion>();
    private bool isChildrenFrozen = false;


    private XRGrabInteractable grabInteractable;

    float radius = 0.3f;
    int totalSlots = 7;
    float angleRange = 135f;

    private Collider lastTriggerCollider = null;

    private float countdown = 0.0f;

    public void OnTriggerEnter(Collider collision)
    {
        if (!collision.gameObject.name.ToLower().Contains("hand") && 
            !collision.gameObject.name.ToLower().Contains("controller"))
            return;
        lastTriggerCollider = collision;
        ToggleSelection();
    }

    public void OnColliderEnter(Collision collision)
    {
        if (!collision.gameObject.name.ToLower().Contains("hand") && 
            !collision.gameObject.name.ToLower().Contains("controller"))
            return;
        lastTriggerCollider = collision.collider;
        ToggleSelection();
    }

    public void ToggleSelection()
    {
        if (countdown > 0f)
            return;

        Collider triggeringCollider = lastTriggerCollider;
        lastTriggerCollider = null;

        if (triggeringCollider != null)
        {
            XRNode triggeringNode = DetermineHandNode(triggeringCollider.name);

            XRNode holdingNode = XRNode.HardwareTracker;
            if (grabInteractable != null && grabInteractable.isSelected && grabInteractable.selectingInteractor != null)
            {
                var interactorGO = grabInteractable.selectingInteractor.gameObject;
                holdingNode = DetermineHandNode(interactorGO.name);
            }

            if (holdingNode == triggeringNode)
                return;
        }

        countdown = 0.5f;

        if (!selfActive)
        {
            parent.interactionManager.DeactivateAll(this);
            Activate(true);
            SetActivePlacement();
        }
        else
        {
            parent.interactionManager.DeactivateAll();
        }

        this.transform.parent.parent.gameObject.GetComponent<blox.Blox>().ResetCounter();
    }



    public void Activate(bool active)
    {
        selection.SetActive(active);
        selfActive = active;
        if (active) counter = 0.0f;

        fixedPositions.Clear();
        fixedRotations.Clear();

        isChildrenFrozen = false;
    }

    public void Deactivate()
    {
        Activate(false);
    }

    public void DeactivateAll()
    {
        Activate(false);
        foreach (SelectionActivation other in others)
        {
            other.Activate(false);
        }
    }
    
    XRNode DetermineHandNode(string objectName)
    {
        if (objectName.Contains("left")) return XRNode.LeftHand;
        if (objectName.Contains("right")) return XRNode.RightHand;
        return XRNode.HardwareTracker;
    }

    // -------- Rest unverändert --------
    [SerializeField] private LayerMask collisionMask;
    private float checkRadius = 0.1f;
    private float verticalOffset = 0.0f;
    private float sideOffset = 0.5f;
    private int maxIterations = 5;

    void SetActivePlacement()
    {
        if (parent.transform.position.y < xrRig.transform.position.y - 0.25f) {
            Vector3 posUpdate = new Vector3 (parent.transform.position .x, xrRig.transform.position.y - 0.2f, parent.transform.position.z);
            parent.transform.position = posUpdate;
        }
        
        List<int> slotIndexes = GetSlotIndexes(children.Count);
        float angleStep = angleRange / 6f; 
        float cameraHeight = xrRig.GetComponentInChildren<Camera>().transform.position.y;
        float adjustedY = cameraHeight - 0.5f;

        Vector3 menuCenter = xrRig.transform.position + xrRig.transform.forward * radius;
        menuCenter.y = adjustedY;

        int iteration = 0;
        bool hasCollision = true;

        while (hasCollision && iteration < maxIterations)
        {
            hasCollision = false;
            bool hitOwnBlock = false;

            for (int i = 0; i < children.Count; i++)
            {
                int slot = slotIndexes[i];
                float angle = -angleRange / 2f + slot * angleStep;

                Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.up);
                Vector3 direction = rotation * xrRig.transform.forward;
                direction.y = 0;
                direction.Normalize();

                Vector3 offset = direction * radius;
                Vector3 childTarget = menuCenter + offset;

                if (Physics.CheckSphere(childTarget, checkRadius, collisionMask, QueryTriggerInteraction.Ignore))
                {
                    Collider[] hits = Physics.OverlapSphere(childTarget, checkRadius, collisionMask, QueryTriggerInteraction.Ignore);
                    List<Collider> validHits = new List<Collider>();

                    foreach (var hit in hits)
                    {
                        if (hit.transform.IsChildOf(this.transform)) hitOwnBlock = true;

                        if (hit.name.ToLower().Contains("border")) continue;

                        validHits.Add(hit);
                    }

                    hasCollision = validHits.Count > 0;
                }
                else
                {
                    hasCollision = false;
                }
            }

            if (hasCollision)
            {
                if (hitOwnBlock)
                    menuCenter.y += verticalOffset;
                else
                    menuCenter += xrRig.transform.right * sideOffset;
            }

            iteration++;
        }

        for (int i = 0; i < children.Count; i++)
        {
            int slot = slotIndexes[i];
            float angle = -angleRange / 2f + slot * angleStep;

            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.up);
            Vector3 direction = rotation * xrRig.transform.forward;
            direction.y = 0;
            direction.Normalize();

            Vector3 offset = direction * radius;
            Vector3 targetPosition = menuCenter + offset;

            children[i].transform.position = targetPosition;
            children[i].transform.LookAt(new Vector3(xrRig.transform.position.x, cameraHeight - 0.8f, xrRig.transform.position.z));
        }

        foreach (GameObject child in children)
        {
            fixedPositions[child] = child.transform.position;
            fixedRotations[child] = child.transform.rotation;
        }

        isChildrenFrozen = true;
    }

    private List<GameObject> children = new List<GameObject>();
    private GameObject xrRig;

    void Start()
    {
        xrRig = GameObject.Find("VR Camera");
        foreach (Transform child in selection.transform)
            children.Add(child.gameObject);
        grabInteractable = GetComponentInParent<XRGrabInteractable>();
    }

    List<int> GetSlotIndexes(int count)
    {
        List<int> indexes = new List<int>();
        int start = (totalSlots - count) / 2;

        for (int i = 0; i < count; i++)
            indexes.Add(start + i);

        return indexes;
    }

    private float counter = 0.0f;
    void Update()
    {
        if (countdown >= 0f) countdown -= Time.deltaTime;
        
        if (isChildrenFrozen)
        {
            foreach (GameObject child in children)
            {
                if (fixedPositions.ContainsKey(child))
                {
                    child.transform.position = fixedPositions[child];
                    child.transform.rotation = fixedRotations[child];
                }
            }
        }

        if (!selection.activeSelf) {
            foreach (SelectionActivation other in others)
            {
                if (other.selfActive) anyOtherActive = true;
            }
            return;
        } 
        else anyOtherActive = true;

        counter += Time.deltaTime;
        if (counter > 12.5f || 
            (xrRig.GetComponentInChildren<Camera>().transform.position - selection.transform.position).magnitude > 2)
        {
            Activate(false);
        }
    }

    public void ResetCounter() {
        counter = 0.0f;
    }
}