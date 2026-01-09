using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.Linq;
using blox;

public class Level3 : MonoBehaviour
{
    [SerializeField] private GameObject targetPlant;
    private Root targetRoot;
    [SerializeField] private GameObject complete;
    [SerializeField] private GameObject generatorZone;
    [SerializeField] private GameObject plantingSocket;
    [SerializeField] private Root root;
    [SerializeField] private TextMeshProUGUI targets;

    private List<Grow> plants = new List<Grow>();
    private int flower = 0;
    private int flowerGoal = 1;
    private int flowerGrown = 0;
    private int flowerGrownGoal = 1;

    private bool pendingCheck = false;
    private float checkInterval = 0.25f;
    private float checkTimer = 0f;

    private bool part_one_completed = false;
    private bool part_two_completed = false;
    private bool part_three_completed = false;
    private bool finished = false;

    [SerializeField] private GameObject[] remove_on_complete;
    [SerializeField] private AudioClip success_part;
    [SerializeField] private AudioClip success_complete;
    private AudioSource source;

    void Start()
    {
        complete.SetActive(false);
        plantingSocket.SetActive(false);
        targetRoot = targetPlant.transform.GetChild(0).GetComponent<Root>();
        UpdateText();
        source = GetComponent<AudioSource>();

        StartCoroutine(RemoveGenerator());
    }

    private IEnumerator RemoveGenerator()
    {
        yield return new WaitForFixedUpdate();
        generatorZone.SetActive(false);
    }

    void Update()
    {
        if (finished) return;
        checkTimer += Time.deltaTime;

        if (flower != flowerGoal)
        {
            if (checkTimer >= checkInterval)
            {
                pendingCheck = true;
                checkTimer = 0f;
            }
        }

        if (!plantingSocket.activeSelf && flower == flowerGoal) plantingSocket.SetActive(true);

        if (flower == flowerGoal)
        {
            var tmp = 0;
            foreach (Grow plant in plants)
            {
                if (plant.currentScale >= 1)
                {
                    tmp += 1;
                }
            }
            flowerGrown = tmp;
        }

        if (flowerGrown == flowerGrownGoal && !part_one_completed) {
            part_one_completed = true;
            source.PlayOneShot(success_part);
        }
        if (flower == flowerGoal && !part_two_completed) {
            part_two_completed = true;
            source.PlayOneShot(success_part);
        }
        
        if (part_one_completed && part_two_completed) {
            finished = true;
            source.PlayOneShot(success_complete);
            complete.SetActive(true);
            foreach (GameObject remove in remove_on_complete) remove.SetActive(false);
        }

        if (root.GetAllConnected().Count == targetRoot.GetAllConnected().Count && !part_three_completed) {
            part_three_completed = true;
            source.PlayOneShot(success_part);
        }
    }

    void LateUpdate()
    {
        if (pendingCheck)
        {
            flower = FlowerCheck() ? flowerGoal : 0;
            pendingCheck = false;
            UpdateText();
        }
    }

    void UpdateText()
    {
        targets.text = GetColoredLine(root.GetAllConnected().Count, targetRoot.GetAllConnected().Count, "Anzahl von Komponenten") + "\n\n" + GetColoredLine(flower, flowerGoal, "korrekte Pflanze") + "\n\n" + GetColoredLine(flowerGrown, flowerGrownGoal, "ausgewachsene Pflanze");
    }

    string GetColoredLine(int current, int max, string label)
    {
        string color = (current >= max) ? "#FFFFFF" : "#FF0000";
        return $"<color={color}>{current}/{max} {label}</color>";
    }

    public void AddPlant(Grow plant)
    {
        if (!plants.Contains(plant) || plant.gameObject == targetPlant)
        {
            plants.Add(plant);
            plant.days_required = 0;
        }
    }

    // ---------------------- Vergleichs-Logik ----------------------

    // Haupt-Check: zuerst Connectoren unsortiert matchen (inkl. ihrer Variablen und Kinder),
    // dann die übrigen Blox unsortiert matchen.
    private bool FlowerCheck()
    {
        // hole alle Blox
        var playerBlox = new List<Blox>(root.GetAllConnected());
        var targetBlox = new List<Blox>(targetRoot.GetAllConnected());
        if (playerBlox.Count != targetBlox.Count)
            return false;

        // 1) Connectoren prüfen (unsortiert, full Compare)
        if (!CheckConnectors())
            return false;

        // 2) Connectoren aus den Listen entfernen, damit sie nicht nochmal geprüft werden
        playerBlox.RemoveAll(b => b is ConnectorBlox);
        targetBlox.RemoveAll(b => b is ConnectorBlox);

        if (playerBlox.Count != targetBlox.Count)
            return false;
        //print("connectors removed correctly");
        // 3) Restliche Blox unsortiert matchen, wobei für jedes Match eine frische visited-Set verwendet wird
        var unmatchedTargets = new List<Blox>(targetBlox);
        foreach (var p in playerBlox)
        {
            if (p == null) continue;

            bool found = false;
            for (int i = 0; i < unmatchedTargets.Count; i++)
            {
                var t = unmatchedTargets[i];
                var visited = new HashSet<(Blox, Blox)>();
                if (CompareBlox(p, t, visited))
                {
                    unmatchedTargets.RemoveAt(i);
                    found = true;
                    break;
                }
            }

            if (!found){
                p.ShowError();
                //print("not found for: " + p.name);
                //print("not found for: " + p.GetComponent<ColorableBlox>().colorVal);
                //print("not found for: " + p.GetComponent<ColorableBlox>().amountVal);
                //print("not found for: " + p.GetComponent<ConnectorBlox>().scaleVal);
                //print("not found for target amount: " + unmatchedTargets.Count);
                return false;
            }
                
        }

        return unmatchedTargets.Count == 0;
    }

    // Connectoren-Matching: für jeden Spieler-Connector wird irgendein Ziel-Connector gesucht,
    // wobei CompareBlox den vollständigen Vergleich inklusive Kinder macht.
    private bool CheckConnectors()
    {
        var playerConnectors = root.allDiverge;
        var targetConnectors = targetRoot.allDiverge;
        
        if (playerConnectors.Count != targetConnectors.Count)
            return false;

        var unmatchedTargets = new List<Blox>(targetConnectors);

        foreach (var pc in playerConnectors)
        {
            bool matched = false;

            // probiere jeden noch ungenutzten Ziel-Connector aus
            for (int i = 0; i < unmatchedTargets.Count; i++)
            {
                var tc = unmatchedTargets[i];
                var visited = new HashSet<(Blox, Blox)>();
                if (CompareBlox(pc, tc, visited))
                {
                    unmatchedTargets.RemoveAt(i);
                    matched = true;
                    break;
                }
            }

            if (!matched){
                pc.ShowError();
                return false; // kein passender Ziel-Connector gefunden
            }
        }

        return unmatchedTargets.Count == 0;
    }

    // CompareBlox prüft Typ, scaleVal, Colorable-Werte (color, scaleVal, amountVal),
    // und bei Connectors rekursiv die connectedBlox (unsortiert). 'visited' schützt vor cycles.
    private bool CompareBlox(Blox p, Blox t, HashSet<(Blox, Blox)> visited = null)
    {
        if (p == null || t == null) return false;

        if (visited == null) visited = new HashSet<(Blox, Blox)>();
        var pair = (p, t);
        if (visited.Contains(pair)) return true; // bereits geprüft → ok
        visited.Add(pair);

        // Typ muss gleich sein
        if (p.transform.gameObject.name != t.transform.gameObject.name)
            return false;

        // Colorable prüfen, falls vorhanden
        var pColorable = p.GetComponent<ColorableBlox>();
        var tColorable = t.GetComponent<ColorableBlox>();
        var pConnector = p.GetComponent<ConnectorBlox>();
        var tConnector = t.GetComponent<ConnectorBlox>();
        if (pColorable != null || tColorable != null)
        {
            if (pColorable == null || tColorable == null) return false; // einer hat Colorable, der andere nicht

            if (Mathf.Abs(pColorable.scaleVal - tColorable.scaleVal) > 0.01f)
                return false;

            if (!ColorsAreEqual(pColorable.colorVal, tColorable.colorVal)) return false;
            
            if (Mathf.Abs(pColorable.scaleVal - tColorable.scaleVal) > 0.01f) return false;

            if (pColorable.amountVal != tColorable.amountVal) return false;
            
            //print("found: " + pColorable.scaleVal + "  " + pColorable.amountVal + "  " + pColorable.colorVal);
            return true;
        }
        else if (pConnector != null || tConnector != null)
        {
            if (pConnector == null || tConnector == null) return false;
            if (Mathf.Abs(pConnector.scaleVal - tConnector.scaleVal) > 0.01f) return false;

            var pConnected = pConnector.GetAllConnected();
            var tConnected = tConnector.GetAllConnected();
            if (pConnected.Count != tConnected.Count)
                return false;
            
            var unmatched = new List<Blox>(tConnected);
            foreach (var pc in pConnected)
            {
                bool found = false;
                for (int i = 0; i < unmatched.Count; i++)
                {
                    var candidate = unmatched[i];
                    if (CompareBlox(pc, candidate, visited))
                    {
                        unmatched.RemoveAt(i);
                        found = true;
                        break;
                    }
                }
                if (!found) {
                    pc.ShowError();
                    //print("connector error");
                    //print("not found for: " + pc.GetComponent<ConnectorBlox>().scaleVal);
                    return false;
                }
            }
            return unmatched.Count == 0;

        } else if (Mathf.Abs(p.scaleVal - t.scaleVal) > 0.01f) return false;

        // Sonstige Blox (Leaves etc.) — scaleVal schon geprüft oben
        return true;
    }

    private bool ColorsAreEqual(Color a, Color b)
    {
        return Mathf.Abs(a.r - b.r) < 0.01f &&
               Mathf.Abs(a.g - b.g) < 0.01f &&
               Mathf.Abs(a.b - b.b) < 0.01f &&
               Mathf.Abs(a.a - b.a) < 0.01f;
    }
}
