using UnityEngine;

/// <summary>
/// Optional instrument hooks. Uses OnGUI if no Canvas is present.
/// Safe without the Unity UI package.
/// </summary>
public class InstrumentPanel : MonoBehaviour
{
    public FadecController fadec;

    void OnGUI()
    {
        if (fadec == null) return;

        GUI.color = Color.green;
        GUI.Label(new Rect(10, 160, 200, 20), $"NR {fadec.nr:F0}%");
        GUI.Label(new Rect(10, 180, 200, 20), $"TGT {fadec.tgt:F0}");
        GUI.Label(new Rect(10, 200, 200, 20), $"TRQ {fadec.torque:F0}%");
        if (!string.IsNullOrEmpty(fadec.warning))
        {
            GUI.color = Color.red;
            GUI.Label(new Rect(10, 220, 200, 20), fadec.warning);
        }
    }
}
