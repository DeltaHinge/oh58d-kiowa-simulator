using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Drives the 2D instrument panel gauges from FADEC state.
/// Attach to a Canvas with Image or RawImage bars, or use OnGUI for quick debug.
/// </summary>
public class InstrumentPanel : MonoBehaviour
{
    public FadecController fadec;

    [Header("Optional UI Bars (Image fillAmount)")]
    public Image rpmBar;
    public Image tgtBar;
    public Image trqBar;

    [Header("Optional Text")]
    public Text rpmText;
    public Text tgtText;
    public Text trqText;
    public Text ngText;
    public Text warningText;

    void Update()
    {
        if (fadec == null) return;

        // Bars
        if (rpmBar) rpmBar.fillAmount = Mathf.Clamp01(fadec.nr / 110f);
        if (tgtBar) tgtBar.fillAmount = Mathf.Clamp01((fadec.tgt - 200f) / 700f);
        if (trqBar) trqBar.fillAmount = Mathf.Clamp01(fadec.torque / 120f);

        // Colors
        if (tgtBar) tgtBar.color = fadec.tgt > 802f ? Color.red : (fadec.tgt > 716f ? Color.yellow : Color.green);
        if (trqBar) trqBar.color = fadec.torque > 112f ? Color.red : (fadec.torque > 100f ? Color.yellow : Color.green);

        // Text
        if (rpmText) rpmText.text = Mathf.RoundToInt(fadec.nr).ToString();
        if (tgtText) tgtText.text = Mathf.RoundToInt(fadec.tgt).ToString();
        if (trqText) trqText.text = Mathf.RoundToInt(fadec.torque) + "%";
        if (ngText) ngText.text = Mathf.RoundToInt(fadec.ng) + "%";
        if (warningText) warningText.text = fadec.warning;
    }
}
