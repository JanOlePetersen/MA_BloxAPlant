using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class flower : MonoBehaviour
{

    [SerializeField] private GameObject[] outerPetals;
    [SerializeField] private GameObject outerPetalsObj;
    [SerializeField] private GameObject[] innerPetals;
    [SerializeField] private GameObject innerPetalsObj;
    [SerializeField] private GameObject[] centerPetals;
    [SerializeField] private GameObject centerPetalsObj;

    private float counter = 0;
    public int pointer = 0;
    // Start is called before the first frame update
    void Start()
    {
        RestartBlossomGrowth();
    }

    // Update is called once per frame
    void Update()
    {
        if (pointer > 21) {
            return;
        }

        counter += Time.deltaTime;

        if (pointer < 7) {
            Scale(outerPetals, 0);
        } else if (pointer < 14) {
            Scale(innerPetals, 1);
        } else if (pointer < 21) {
            Scale(centerPetals, 2);
        }
    }

    private void Scale(GameObject[] obj, int stage) {
        if (counter * 5 > 1) {
            obj[pointer - (stage * 7)].transform.localScale = new Vector3 (1, 1, 1);
            pointer += 1;
            counter = 0;
        } else obj[pointer -(stage * 7)].transform.localScale = new Vector3 (counter * 5, counter * 5, counter * 5);
    }


    public void RestartBlossomGrowth() {
        SetToZero();
        pointer = 0;      
    }


    public void SetToZero () {
        pointer = 22;
        for (var i = 0; i < outerPetals.Length; i++) {
            outerPetals[i].transform.localScale *= 0;
        }

        for (var i = 0; i < innerPetals.Length; i++) {
            innerPetals[i].transform.localScale *= 0;
        }

        for (var i = 0; i < centerPetals.Length; i++) {
            centerPetals[i].transform.localScale *= 0;
        }
    }

    public void SetActiveCircles(int amount) {
        if (amount >= 2) innerPetalsObj.SetActive(true);
        else innerPetalsObj.SetActive(false);
        if (amount == 3) centerPetalsObj.SetActive(true);
        else centerPetalsObj.SetActive(false);
    }
}
