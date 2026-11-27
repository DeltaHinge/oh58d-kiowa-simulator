using UnityEngine;

/// <summary>
/// Creates the basic scene objects at runtime if none exist.
/// Drop this on an empty GameObject in a new scene, or call from a bootstrap.
/// </summary>
public class SceneBootstrap : MonoBehaviour
{
    void Start()
    {
        // Helicopter
        if (FindObjectOfType<HelicopterController>() == null)
        {
            var heli = new GameObject("OH-58D");
            heli.transform.position = new Vector3(0, 5, 0);
            heli.AddComponent<FadecController>();
            heli.AddComponent<HelicopterController>();
            heli.AddComponent<InputManager>();

            // Simple visual
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.transform.SetParent(heli.transform);
            body.transform.localScale = new Vector3(1.5f, 1f, 3f);
            body.transform.localPosition = new Vector3(0, 0, 0.3f);
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.29f, 0.35f, 0.16f);
            body.GetComponent<Renderer>().material = mat;

            // Rotor
            var rotor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rotor.transform.SetParent(heli.transform);
            rotor.transform.localScale = new Vector3(0.1f, 0.02f, 0.1f);
            rotor.transform.localPosition = new Vector3(0, 0.6f, 0);
            Destroy(rotor.GetComponent<Collider>());
        }

        // Terrain
        if (FindObjectOfType<ProceduralTerrain>() == null)
        {
            var terrain = new GameObject("Terrain");
            terrain.AddComponent<ProceduralTerrain>();
        }

        // Camera follow
        var cam = Camera.main;
        if (cam != null && cam.GetComponent<CameraFollow>() == null)
            cam.gameObject.AddComponent<CameraFollow>();
    }
}

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 4, -12);

    void LateUpdate()
    {
        if (target == null)
        {
            var h = FindObjectOfType<HelicopterController>();
            if (h) target = h.transform;
            return;
        }
        transform.position = target.position + target.rotation * offset;
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}
