using UnityEngine;
using System.Collections.Generic;
using TMPro;
using blox;

public class Level1 : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI targets;
    [SerializeField] private GameObject complete;
    [SerializeField] private GameObject[] remove_on_complete;
    [SerializeField] private Root root;
    private List<Grow> plants = new List<Grow>();
    private int flower = 0;
    private int leaf = 0;
    private int diverge = 0;
    private int flowerGoal = 5;
    private int leafGoal = 4;
    private int divergeGoal = 2;
    private bool part_one_completed = false;
    private bool part_two_completed = false;
    private bool part_three_completed = false;

    private bool finished = false;

    [SerializeField] private AudioClip success_part;
    [SerializeField] private AudioClip success_complete;
    private AudioSource source;


    void Start() {
        complete.SetActive(false);
        UpdateText();
        source = GetComponent<AudioSource>();
    }

    private int otherFlowers = 0;
    void Update() {
        if (root.allFlower.Count < 1 || finished) return;
        flower = Checkflowers(root.allFlower);
        leaf = root.allLeaf.Count;
        diverge = root.allDiverge.Count;
        UpdateText();

        if (flower >= flowerGoal && !part_one_completed) {
            part_one_completed = true;
            source.PlayOneShot(success_part);
        }
        if (leaf >= leafGoal && !part_two_completed) {
            part_two_completed = true;
            source.PlayOneShot(success_part);
        }
        if (diverge >= divergeGoal && !part_three_completed) {
            part_three_completed = true;
            source.PlayOneShot(success_part);
        }
    }

    void UpdateText() {
        targets.text = "\n" + GetColoredLine(flower, flowerGoal, "angepasste Blüten")+ "\n\n" + GetColoredLine(diverge, divergeGoal, "Abzweigungen") + "\n\n" + GetColoredLine(leaf, leafGoal, "Blätter") ;
        if (part_one_completed && part_two_completed && part_three_completed) {
            finished = true;
            source.PlayOneShot(success_complete);
            complete.SetActive(true);
            foreach (GameObject remove in remove_on_complete) remove.SetActive(false);
        }
    }

    string GetColoredLine(int current, int max, string label)
    {
        string color = (current >= max) ? "#FFFFFF" : "#FF0000";
        return $"<color={color}>{current}/{max} {label}</color>";
    }


    int Checkflowers(List<Blox> flowers) {
        var tmp = 0;
        otherFlowers = 0;

        foreach (Blox f in flowers) {
            if (f.gameObject.GetComponent<ColorableBlox>().colorVal != new Color(1, 1, 1) || f.gameObject.GetComponent<ColorableBlox>().scaleVal != 0.25f || f.gameObject.GetComponent<ColorableBlox>().amountVal != 3) {
                tmp += 1;
            } else otherFlowers += 1;
        }

        return tmp;
    }

    public void AddPlant(Grow plant) {
        if (!plants.Contains(plant)) {
            plants.Add(plant);
            plant.days_required = 0;
        }
    }
}