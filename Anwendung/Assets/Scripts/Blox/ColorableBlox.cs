using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace blox
{
    [RequireComponent(typeof(Blox))]
    public class ColorableBlox : MonoBehaviour
    {
        private MeshRenderer bloxMeshRenderer;
        [SerializeField] private MeshRenderer colorSelection;
        private List<MeshRenderer> blossomMeshes = new List<MeshRenderer>();
        private GameObject[] blossomGameObjects;

        [SerializeField] private AudioClip coloringSound;
        [SerializeField] private AudioClip scalingSound;
        [SerializeField] private AudioClip amountingSound;
        private AudioSource audioSrc;

        public Color colorVal;
        public float scaleVal = 1f;
        public int amountVal = 3;

        private void Start()
        {
            var blox = GetComponent<Blox>();
            bloxMeshRenderer = blox.BloxGameObject.GetComponent<MeshRenderer>();
            colorVal = bloxMeshRenderer.material.color;
            blossomGameObjects = blox.blossomGameObjects;
            foreach (GameObject blossom in blossomGameObjects){
                blossomMeshes.Add(blossom.GetComponent<MeshRenderer>());
            }
            colorVal = blossomMeshes[0].material.color;
            
            audioSrc = GetComponent<AudioSource>();
            SetColor(colorVal);
            StartCoroutine(IncreaseVolume());
        }

        private IEnumerator IncreaseVolume()
        {
            yield return new WaitForSeconds(2f);
            audioSrc.volume = 0.6f;
        }

        public void SetColor(Color color)
        {
            bloxMeshRenderer.material.color = color;
            colorVal = bloxMeshRenderer.material.color;
            
            foreach (MeshRenderer blossom in blossomMeshes) {
                blossom.material.color = color;
            }
            color.a = 0.588f;
            colorSelection.material.color = color;

            //Coloring Sound
            audioSrc.PlayOneShot(coloringSound);
        }

        public void SetScale(float scale)
        {
            var blox = GetComponent<Blox>();
            scaleVal = scale * 2.5f;
            blox.PlantGameObject.transform.localScale = new Vector3(scaleVal, scaleVal, scaleVal);

            audioSrc.PlayOneShot(scalingSound);
        }

        public void SetAmount(int amount)
        {
            var blox = GetComponent<Blox>();
            if (blox.plantGameObject.GetComponent<flower>() == null) {
                return;
            }
            blox.plantGameObject.GetComponent<flower>().RestartBlossomGrowth();
            blox.plantGameObject.GetComponent<flower>().SetActiveCircles(amount);
            amountVal = amount;

            audioSrc.PlayOneShot(amountingSound);
        }
    }
}