using UnityEngine;

/// <summary>
/// Builds a low-poly OH-58D style mesh at runtime from primitives.
/// Olive drab, flat shading look. Call Build() once.
/// </summary>
public class OH58DMeshBuilder : MonoBehaviour
{
    public Color olive = new Color(0.29f, 0.35f, 0.16f);
    public Color oliveDark = new Color(0.23f, 0.28f, 0.13f);
    public Color oliveLight = new Color(0.35f, 0.42f, 0.19f);

    public Transform rotor;
    public Transform tailRotor;

    public void Build()
    {
        // Clear existing children
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        // Fuselage
        AddBox("Fuselage", new Vector3(1.5f, 1.0f, 3.0f), new Vector3(0, 0.05f, 0.3f), olive);
        AddBox("Nose", new Vector3(1.2f, 0.85f, 1.4f), new Vector3(0, 0f, 2.1f), oliveLight);
        AddBox("Cabin", new Vector3(1.15f, 0.5f, 1.4f), new Vector3(0, 0.35f, 2.3f), new Color(0.1f, 0.23f, 0.29f));
        AddBox("Belly", new Vector3(1.2f, 0.2f, 2.2f), new Vector3(0, -0.42f, 0.4f), oliveDark);

        // Tail boom
        AddBox("Boom", new Vector3(0.28f, 0.28f, 3.4f), new Vector3(0, 0.05f, -3.2f), olive);
        AddBox("BoomEnd", new Vector3(0.2f, 0.2f, 0.9f), new Vector3(0, 0.03f, -5.0f), oliveDark);

        // Vertical fin
        AddBox("Fin", new Vector3(0.05f, 1.0f, 0.5f), new Vector3(0, 0.65f, -5.5f), olive);
        AddBox("Stabilizer", new Vector3(1.5f, 0.04f, 0.25f), new Vector3(0, 0.2f, -4.9f), olive);

        // Mast and MMS
        AddCylinder("Mast", 0.08f, 0.5f, new Vector3(0, 0.7f, -0.3f), oliveDark);
        AddSphere("MMS", 0.18f, new Vector3(0, 1.15f, -0.3f), new Color(0.2f, 0.2f, 0.2f));

        // Skids
        AddBox("SkidL", new Vector3(0.08f, 0.08f, 2.2f), new Vector3(-0.6f, -0.7f, 0.3f), new Color(0.3f, 0.3f, 0.3f));
        AddBox("SkidR", new Vector3(0.08f, 0.08f, 2.2f), new Vector3(0.6f, -0.7f, 0.3f), new Color(0.3f, 0.3f, 0.3f));
        AddBox("SkidStrutL", new Vector3(0.06f, 0.4f, 0.06f), new Vector3(-0.55f, -0.45f, 0.3f), new Color(0.3f, 0.3f, 0.3f));
        AddBox("SkidStrutR", new Vector3(0.06f, 0.4f, 0.06f), new Vector3(0.55f, -0.45f, 0.3f), new Color(0.3f, 0.3f, 0.3f));

        // Main rotor (visual)
        var rotorObj = new GameObject("MainRotor");
        rotorObj.transform.SetParent(transform);
        rotorObj.transform.localPosition = new Vector3(0, 1.0f, -0.3f);
        rotor = rotorObj.transform;
        for (int i = 0; i < 4; i++)
        {
            var blade = AddBox("Blade" + i, new Vector3(0.12f, 0.02f, 3.5f), Vector3.zero, oliveDark);
            blade.transform.SetParent(rotor);
            blade.transform.localRotation = Quaternion.Euler(0, i * 90f, 0);
            blade.transform.localPosition = blade.transform.localRotation * new Vector3(0, 0, 1.7f);
        }

        // Tail rotor
        var trObj = new GameObject("TailRotor");
        trObj.transform.SetParent(transform);
        trObj.transform.localPosition = new Vector3(0.15f, 0.65f, -5.5f);
        tailRotor = trObj.transform;
        for (int i = 0; i < 2; i++)
        {
            var blade = AddBox("TRBlade" + i, new Vector3(0.04f, 0.6f, 0.04f), Vector3.zero, oliveDark);
            blade.transform.SetParent(tailRotor);
            blade.transform.localRotation = Quaternion.Euler(i * 90f, 0, 0);
        }

        // Weapon pylons (stubs)
        AddBox("PylonL", new Vector3(0.15f, 0.08f, 0.4f), new Vector3(-0.9f, -0.15f, 0.2f), oliveDark);
        AddBox("PylonR", new Vector3(0.15f, 0.08f, 0.4f), new Vector3(0.9f, -0.15f, 0.2f), oliveDark);
    }

    GameObject AddBox(string name, Vector3 scale, Vector3 pos, Color col)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(transform);
        go.transform.localScale = scale;
        go.transform.localPosition = pos;
        go.GetComponent<Renderer>().material = FlatMat(col);
        Destroy(go.GetComponent<Collider>());
        return go;
    }

    GameObject AddCylinder(string name, float radius, float height, Vector3 pos, Color col)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(transform);
        go.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
        go.transform.localPosition = pos;
        go.GetComponent<Renderer>().material = FlatMat(col);
        Destroy(go.GetComponent<Collider>());
        return go;
    }

    GameObject AddSphere(string name, float radius, Vector3 pos, Color col)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name;
        go.transform.SetParent(transform);
        go.transform.localScale = Vector3.one * radius * 2f;
        go.transform.localPosition = pos;
        go.GetComponent<Renderer>().material = FlatMat(col);
        Destroy(go.GetComponent<Collider>());
        return go;
    }

    Material FlatMat(Color c)
    {
        var m = new Material(Shader.Find("Standard"));
        m.color = c;
        m.SetFloat("_Glossiness", 0f);
        m.SetFloat("_Metallic", 0f);
        return m;
    }
}
