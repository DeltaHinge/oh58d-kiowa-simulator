using UnityEngine;

/// <summary>
/// OnGUI instrument overlay. Works without Canvas setup.
/// Shows RPM, TGT, TRQ, Ng, loadout, and warnings.
/// </summary>
public class InstrumentOverlay : MonoBehaviour
{
    public FadecController fadec;
    public LoadoutSystem loadout;

    void OnGUI()
    {
        if (fadec == null) return;

        GUI.color = Color.green;
        GUI.skin.label.fontSize = 14;
        GUI.skin.box.fontSize = 12;

        // Top-left HUD
        GUI.Box(new Rect(10, 10, 180, 140), "OH-58D");
        GUI.Label(new Rect(20, 35, 160, 20), $"NR   {fadec.nr:F0}%");
        GUI.Label(new Rect(20, 55, 160, 20), $"NG   {fadec.ng:F0}%");
        GUI.Label(new Rect(20, 75, 160, 20), $"TGT  {fadec.tgt:F0}°C");
        GUI.Label(new Rect(20, 95, 160, 20), $"TRQ  {fadec.torque:F0}%");
        GUI.Label(new Rect(20, 115, 160, 20), $"LOAD { (loadout ? loadout.currentName : "—") }");

        if (!string.IsNullOrEmpty(fadec.warning))
        {
            GUI.color = Color.red;
            GUI.Label(new Rect(20, 155, 200, 20), fadec.warning);
        }

        // Bottom-right vertical bars
        float barX = Screen.width - 80;
        DrawBar(barX, 100, 20, 120, fadec.nr / 110f, "NR", fadec.nr > 105f ? Color.red : Color.green);
        DrawBar(barX + 30, 100, 20, 120, (fadec.tgt - 200f) / 700f, "TGT", fadec.tgt > 802f ? Color.red : (fadec.tgt > 716f ? Color.yellow : Color.green));
        DrawBar(barX + 60, 100, 20, 120, fadec.torque / 120f, "TRQ", fadec.torque > 112f ? Color.red : (fadec.torque > 100f ? Color.yellow : Color.green));
    }

    void DrawBar(float x, float y, float w, float h, float fill, string label, Color col)
    {
        GUI.color = Color.gray;
        GUI.Box(new Rect(x, y, w, h), "");
        GUI.color = col;
        float fh = h * Mathf.Clamp01(fill);
        GUI.DrawTexture(new Rect(x + 2, y + h - fh - 2, w - 4, fh), Texture2D.whiteTexture);
        GUI.color = Color.green;
        GUI.Label(new Rect(x, y + h + 2, 40, 20), label);
    }
}
