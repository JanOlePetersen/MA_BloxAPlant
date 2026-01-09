using UnityEngine;
using blox;

public class DemoSceneActivator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GeneratorZone generatorZone;
    
    [Header("Objects to Enable - Step 1 (4+ nodes in generator)")]
    [SerializeField] private GameObject[] step1Objects;
    
    [Header("Objects to Enable - Step 2 (all nodes removed at once)")]
    [SerializeField] private GameObject[] step2Objects;
    
    [Header("Objects to Enable - Step 3 (optional)")]
    [SerializeField] private GameObject[] step3Objects;
    
    [Header("Settings")]
    [SerializeField] private int requiredNodeCount = 4;
    [SerializeField] private float checkInterval = 0.25f;
    
    private float checkTimer = 0f;
    private int previousNodeCount = 0;
    private bool step1Completed = false;
    private bool step2Completed = false;
    private bool step3Completed = false;

    void Start()
    {
        // Disable all objects initially
        DisableAllObjects();
        
        // Initialize previous node count
        if (generatorZone != null && generatorZone.Root != null)
        {
            previousNodeCount = generatorZone.Root.GetAllConnected().Count;
        }
    }

    void Update()
    {
        checkTimer += Time.deltaTime;

        if (checkTimer >= checkInterval)
        {
            CheckRequirements();
            checkTimer = 0f;
        }
    }

    private void CheckRequirements()
    {
        if (generatorZone == null || generatorZone.Root == null)
            return;

        int currentNodeCount = generatorZone.Root.GetAllConnected().Count;

        // Step 1: Check if generator has 4 or more nodes
        if (!step1Completed && currentNodeCount >= requiredNodeCount)
        {
            EnableStepObjects(step1Objects, 1);
            step1Completed = true;
        }

        // Step 2: Check if all nodes were removed at once (went from >=4 to 0 or very few)
        if (step1Completed && !step2Completed)
        {
            // Detect if nodes were removed at once: previous count was >= required, now is much lower
            if (previousNodeCount >= requiredNodeCount && currentNodeCount < requiredNodeCount)
            {
                EnableStepObjects(step2Objects, 2);
                step2Completed = true;
            }
        }

        // Step 3: Optional third step (can be triggered by any condition you want)
        // Currently disabled, but you can add logic here if needed
        // if (step2Completed && !step3Completed)
        // {
        //     // Add your condition here
        //     EnableStepObjects(step3Objects, 3);
        //     step3Completed = true;
        // }

        // Update previous node count for next check
        previousNodeCount = currentNodeCount;
    }

    private void DisableAllObjects()
    {
        DisableObjects(step1Objects);
        DisableObjects(step2Objects);
        DisableObjects(step3Objects);
    }

    private void DisableObjects(GameObject[] objects)
    {
        if (objects == null) return;
        
        foreach (GameObject obj in objects)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    private void EnableStepObjects(GameObject[] objects, int stepNumber)
    {
        if (objects == null || objects.Length == 0) return;

        foreach (GameObject obj in objects)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }
}

