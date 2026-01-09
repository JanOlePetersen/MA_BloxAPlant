using UnityEngine;

public class ColliderDebug : MonoBehaviour
{
    public Material wireframeMaterial;

    void Start()
    {
        foreach (var col in FindObjectsOfType<Collider>())
        {
            GameObject vis = null;

            if (col is BoxCollider box)
            {
                vis = GameObject.CreatePrimitive(PrimitiveType.Cube);
                vis.transform.SetParent(col.transform, false);
                vis.transform.localPosition = box.center;
                vis.transform.localRotation = Quaternion.identity;
                vis.transform.localScale = box.size;
            }
            else if (col is SphereCollider sphere)
            {
                vis = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                vis.transform.SetParent(col.transform, false);
                vis.transform.localPosition = sphere.center;
                vis.transform.localRotation = Quaternion.identity;
                float d = sphere.radius * 2f;
                vis.transform.localScale = new Vector3(d, d, d);
            }
            else if (col is CapsuleCollider capsule)
            {
                vis = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                vis.transform.SetParent(col.transform, false);
                vis.transform.localPosition = capsule.center;
                vis.transform.localRotation = Quaternion.identity;

                float radius = capsule.radius * 2f;
                float height = capsule.height;

                // Unity Capsules are vertical (Y-axis)
                Vector3 scale = Vector3.one;
                switch (capsule.direction)
                {
                    case 0: // X-axis
                        scale = new Vector3(height, radius, radius);
                        break;
                    case 1: // Y-axis
                        scale = new Vector3(radius, height, radius);
                        break;
                    case 2: // Z-axis
                        scale = new Vector3(radius, radius, height);
                        break;
                }
                vis.transform.localScale = scale;
            }
            else if (col is MeshCollider mesh)
            {
                if (mesh.sharedMesh == null) continue;

                vis = new GameObject("MeshColliderVis");
                vis.transform.SetParent(col.transform, false);
                vis.transform.localPosition = Vector3.zero;
                vis.transform.localRotation = Quaternion.identity;
                vis.transform.localScale = Vector3.one;

                var mf = vis.AddComponent<MeshFilter>();
                var mr = vis.AddComponent<MeshRenderer>();
                mf.sharedMesh = mesh.sharedMesh;
                if (wireframeMaterial != null)
                    mr.material = wireframeMaterial;
            }

            if (vis != null)
            {
                vis.name = "ColliderVis_" + col.GetType().Name;
                DestroyImmediate(vis.GetComponent<Collider>()); // Entferne Collider vom Visual
                var renderer = vis.GetComponent<Renderer>();
                if (renderer && wireframeMaterial != null)
                {
                    renderer.material = wireframeMaterial;
                }
            }
        }
    }
}
