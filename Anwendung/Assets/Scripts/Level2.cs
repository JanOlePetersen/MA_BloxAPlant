using UnityEngine;
using System.Collections.Generic;
using TMPro;
using blox;

public class Level2 : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI targets;
    [SerializeField] private GameObject complete;
    [SerializeField] private int amountNeeded = 4;
    [SerializeField] private GameObject originPlant;
    [SerializeField] private GeneratorZone generatorZone;
    private List<Grow> plants = new List<Grow>();
    private int fullyGrown = 0;
    [SerializeField] private bool isLevel2 = false;
    [SerializeField] private GameObject[] remove_on_complete;

    private bool finished = false;
    private bool flowerSubgoalCompleted = false;
    private int flowerCount = 0;
    private int flowerGoal = 4;

    private bool pendingCheck = false;
    private float checkInterval = 0.25f;
    private float checkTimer = 0f;

    [SerializeField] private AudioClip success_part;
    [SerializeField] private AudioClip success_complete;
    private AudioSource source;

    void Start() {
        complete.SetActive(false);
        UpdateText();
        source = GetComponent<AudioSource>();
    }

    void Update() {
        if (finished) return;
        
        // Check flower subgoal when isLevel2 is false
        if (!isLevel2)
        {
            checkTimer += Time.deltaTime;
            if (checkTimer >= checkInterval)
            {
                pendingCheck = true;
                checkTimer = 0f;
            }
        }
        
        if (plants.Count > 0) CheckFlowers();
    }

    void LateUpdate()
    {
        if (pendingCheck && !isLevel2)
        {
            CheckFlowerSubgoal();
            pendingCheck = false;
            UpdateText();
        }
    }

    void UpdateText() {
        string text = "";
        
        // Add flower subgoal when isLevel2 is false
        if (!isLevel2)
        {
            text += GetColoredLine(flowerCount, flowerGoal, "Blüten im Generator") + "\n\n";
        }
        
        text += GetColoredLine(fullyGrown, amountNeeded, "Ausgewachsene Pflanzen");
        
        targets.text = text;
        
        if (fullyGrown >= amountNeeded) {
            finished = true;
            source.PlayOneShot(success_complete);
            complete.SetActive(true);
            foreach (GameObject remove in remove_on_complete) remove.SetActive(false);
        }
    }

    string GetColoredLine(int current, int max)
    {
        string color = (current >= max) ? "#FFFFFF" : "#FF0000";
        return $"<color={color}>{current}/{max}</color>";
    }

    string GetColoredLine(int current, int max, string label)
    {
        string color = (current >= max) ? "#FFFFFF" : "#FF0000";
        return $"<color={color}>{current}/{max} {label}</color>";
    }

    void CheckFlowerSubgoal()
    {
        if (generatorZone == null || generatorZone.Root == null)
            return;

        flowerCount = generatorZone.Root.allFlower.Count;

        if (flowerCount >= flowerGoal && !flowerSubgoalCompleted)
        {
            flowerSubgoalCompleted = true;
            source.PlayOneShot(success_part);
        }
    }

    void CheckFlowers() {
        var tmp = 0;
        foreach (Grow plant in plants) {
            if (plant.currentScale >= 1) {
                tmp += 1;
            }
        }
        fullyGrown = tmp;
        UpdateText();
    }

    public void AddPlant(Grow plant) {
        if (!plants.Contains(plant) || plant.gameObject == originPlant) {
            plants.Add(plant);
            if (isLevel2) plant.days_required = 0;
            else plant.days_required = 3;
        }
    }
}