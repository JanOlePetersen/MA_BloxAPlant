using System.Collections.Generic;
using blox.procedural;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace blox
{
    public class Root : MonoBehaviour
    {
        [SerializeField] private GameObject plantBasePrefab;
        [SerializeField] private CubicBezier cubicBezier;
        [SerializeField] private GameObject Root_Area;

        [SerializeField] private GameObject Clone_Plant;

        public CubicBezier CubicBezier => cubicBezier;

        private List<Blox> allBlox = new List<Blox>();
        [HideInInspector] public List<Blox> allFlower = new List<Blox>();
        [HideInInspector] public List<Blox> allLeaf = new List<Blox>();
        [HideInInspector]  public List<Blox> allDiverge = new List<Blox>();
        private GameObject root;

        private void Awake () {
            ClearAllBlox();
            allDiverge.Clear();
            allFlower.Clear();
            allLeaf.Clear();
        }

        public bool HasBlox() => allBlox.Count > 0;
        
        public void AddBlox(Blox blox)
        {
            if(!allBlox.Contains(blox))
                allBlox.Add(blox);
            
            if(!allFlower.Contains(blox) && blox.name.ToLower().Contains("blossom"))
                allFlower.Add(blox);
            
            if(!allLeaf.Contains(blox) && blox.name.ToLower().Contains("leaf"))
                allLeaf.Add(blox);
            
            if(!allDiverge.Contains(blox) && blox.name.ToLower().Contains("connector"))
                allDiverge.Add(blox);
        }
        
        public void RemoveBlox(Blox blox)
        {
            allBlox.Remove(blox);

            if(allFlower.Contains(blox))
                allFlower.Remove(blox);
            
            if(allLeaf.Contains(blox))
                allLeaf.Remove(blox);
            
            if(allDiverge.Contains(blox))
                allDiverge.Remove(blox);
        }

        public GameObject GetPlantGameObject()
        {
            var plantGameObject = Instantiate(Clone_Plant);

            root = Instantiate(Root_Area);
            root.transform.SetParent(plantGameObject.transform);

            foreach (var blox in allBlox)
            {
                blox.GetComponent<XRGrabInteractable>().enabled = false;
                blox.transform.SetParent(plantGameObject.transform);
                blox.BezierMeshGenerator.Generate = false;
                blox.BezierMeshGenerator.enabled = false;
                blox.onFlower = true;
                blox.GetComponent<AudioSource>().enabled = false;

                // var meshGameObject = new GameObject("Generated Mesh from " + blox.BezierMeshGenerator.gameObject.name);
                // meshGameObject.AddComponent<MeshFilter>();
                // meshGameObject.AddComponent<MeshRenderer>();
                //
                // meshGameObject.GetComponent<MeshFilter>().mesh =
                //     blox.BezierMeshGenerator.GetComponent<MeshFilter>().mesh;
                // meshGameObject.GetComponent<MeshRenderer>().material = 
                
                blox.BezierMeshGenerator.transform.SetParent(plantGameObject.transform);
            }

            var plantBase = Instantiate(plantBasePrefab);
            plantBase.transform.SetPositionAndRotation(plantBasePrefab.transform.position, plantBasePrefab.transform.rotation);
            plantBase.transform.SetParent(plantGameObject.transform);
            
            return plantGameObject;
        }

        public void ClearAllBlox()
        {
            allBlox.Clear();
        }

        public List<Blox> GetAllConnected() {
            return allBlox;
        }
    }
}