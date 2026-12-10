using UnityEngine;
public class RoadExtensionBuilder : MonoBehaviour
{
    public GameObject barrelPrefab;
    public GameObject cratePrefab;
    public GameObject conePrefab;
    public GameObject barrierPrefab;
    
    private void Start()
    {
        BuildRoad();
    }
    private void BuildRoad()
    {
        GameObject section = new GameObject("Road Section 2");
        section.transform.position = new Vector3(0, 0, 286.5f);
        CreatePart(section.transform, PrimitiveType.Cube, "Asphalt", new Vector3(0, -0.15f, 0), new Vector3(20, 0.3f, 200), new Color(0.22f, 0.22f, 0.22f));
        CreatePart(section.transform, PrimitiveType.Cube, "Left road line", new Vector3(-9.4f, 0.02f, 0), new Vector3(0.18f, 0.04f, 200), Color.white);
        CreatePart(section.transform, PrimitiveType.Cube, "Right road line", new Vector3(9.4f, 0.02f, 0), new Vector3(0.18f, 0.04f, 200), Color.white);
        for (int z = -90; z <= 90; z += 15)
        {
            CreatePart(section.transform, PrimitiveType.Cube, "Center lane marking", new Vector3(0, 0.025f, z), new Vector3(0.2f, 0.04f, 7), Color.yellow);
        }
        CreateObstacle(section.transform, barrelPrefab, -5.5f, -78);
        CreateObstacle(section.transform, cratePrefab, 5.5f, -60);
        CreateObstacle(section.transform, conePrefab, 0, -42);
        CreateObstacle(section.transform, cratePrefab, -5.5f, -24);
        CreateObstacle(section.transform, barrelPrefab, 5.5f, -6);
        CreateObstacle(section.transform, barrierPrefab, 0, 12);
        CreateObstacle(section.transform, conePrefab, -5.5f, 30);
        CreateObstacle(section.transform, cratePrefab, 5.5f, 48);
        CreateObstacle(section.transform, barrelPrefab, 0, 66);
        CreateObstacle(section.transform, barrierPrefab, -5.5f, 84);
    }
    private void CreateObstacle(Transform parent, GameObject prefab, float x, float z)
    {
        if (prefab == null)
        {
            Debug.LogWarning("Falta asignar un prefab de obstáculo.");
            return;
        }

        GameObject obstacle = Instantiate(prefab, parent);
        if (obstacle.GetComponent<BoxCollider>() == null)
            obstacle.AddComponent<BoxCollider>();
        obstacle.transform.localPosition = new Vector3(x, 0, z);
        obstacle.transform.localRotation = Quaternion.identity;

        Rigidbody body = obstacle.GetComponent<Rigidbody>();

        if (body == null)
            body = obstacle.AddComponent<Rigidbody>();
            body.mass = 50f;
            body.linearDamping = 0f;
            body.angularDamping = 0.05f;
            body.collisionDetectionMode = CollisionDetectionMode.Discrete;

            MeshCollider[] meshColliders = obstacle.GetComponentsInChildren<MeshCollider>();

            foreach (MeshCollider mesh in meshColliders)
                mesh.convex = true;

        if (obstacle.GetComponentInChildren<Collider>() == null)
            obstacle.AddComponent<BoxCollider>();
    }
    private void CreatePart(Transform parent, PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material.color = color;
    }
}
