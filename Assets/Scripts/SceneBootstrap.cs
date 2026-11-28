using UnityEngine;

/// <summary>
/// Creates the full scene at runtime: OH-58D with mesh, FADEC, loadouts,
/// instrument overlay, rotor animator, terrain, and chase camera.
/// </summary>
public class SceneBootstrap : MonoBehaviour
{
    void Start()
    {
        // Helicopter
        var heli = new GameObject("OH-58D");
        heli.transform.position = new Vector3(0, 8, 0);

        var fadec = heli.AddComponent<FadecController>();
        var controller = heli.AddComponent<HelicopterController>();
        controller.fadec = fadec;

        var loadout = heli.AddComponent<LoadoutSystem>();

        var input = heli.AddComponent<InputManager>();
        input.heli = controller;
        input.fadec = fadec;
        input.loadout = loadout;
        var overlay = heli.AddComponent<InstrumentOverlay>();
        overlay.fadec = fadec;
        overlay.loadout = loadout;

        var mesh = heli.AddComponent<OH58DMeshBuilder>();
        mesh.Build();

        var rotorAnim = heli.AddComponent<RotorAnimator>();
        rotorAnim.fadec = fadec;
        rotorAnim.mainRotor = mesh.rotor;
        rotorAnim.tailRotor = mesh.tailRotor;

        // Terrain
        var terrain = new GameObject("Terrain");
        terrain.AddComponent<ProceduralTerrain>();

        // Camera
        var cam = Camera.main;
        if (cam == null)
        {
            var camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
        }
        var follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = heli.transform;

        // Light
        if (Object.FindFirstObjectByType<Light>() == null)
        {
            var light = new GameObject("Sun");
            var l = light.AddComponent<Light>();
            l.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
    }
}

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 5, -14);
    public float smooth = 5f;

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smooth);
        transform.LookAt(target.position + Vector3.up);
    }
}
