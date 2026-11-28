using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// UI Toolkit instrument panel controller.
/// Expects a UIDocument whose visual tree matches Instruments.uxml.
/// Updates NR, TGT, TRQ, Ng, loadout, and warnings from FADEC.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class UIToolkitInstruments : MonoBehaviour
{
    public FadecController fadec;
    public LoadoutSystem loadout;

    private VisualElement nrFill, tgtFill, trqFill;
    private Label nrValue, tgtValue, trqValue, ngLabel, loadoutLabel, warningLabel;

    void OnEnable()
    {
        var doc = GetComponent<UIDocument>();
        if (doc == null || doc.rootVisualElement == null) return;

        var root = doc.rootVisualElement;
        nrFill = root.Q("nr-fill");
        tgtFill = root.Q("tgt-fill");
        trqFill = root.Q("trq-fill");
        nrValue = root.Q<Label>("nr-value");
        tgtValue = root.Q<Label>("tgt-value");
        trqValue = root.Q<Label>("trq-value");
        ngLabel = root.Q<Label>("ng-label");
        loadoutLabel = root.Q<Label>("loadout-label");
        warningLabel = root.Q<Label>("warning");
    }

    void Update()
    {
        if (fadec == null) return;

        float nrPct = Mathf.Clamp01(fadec.nr / 110f);
        float tgtPct = Mathf.Clamp01((fadec.tgt - 200f) / 700f);
        float trqPct = Mathf.Clamp01(fadec.torque / 120f);

        if (nrFill != null) nrFill.style.height = new StyleLength(new Length(nrPct * 100f, LengthUnit.Percent));
        if (tgtFill != null) tgtFill.style.height = new StyleLength(new Length(tgtPct * 100f, LengthUnit.Percent));
        if (trqFill != null) trqFill.style.height = new StyleLength(new Length(trqPct * 100f, LengthUnit.Percent));

        if (nrValue != null) nrValue.text = Mathf.RoundToInt(fadec.nr).ToString();
        if (tgtValue != null) tgtValue.text = Mathf.RoundToInt(fadec.tgt).ToString();
        if (trqValue != null) trqValue.text = Mathf.RoundToInt(fadec.torque).ToString();

        if (ngLabel != null) ngLabel.text = $"NG {Mathf.RoundToInt(fadec.ng)}%";
        if (loadoutLabel != null && loadout != null)
            loadoutLabel.text = $"LOAD {loadout.currentName}";

        if (warningLabel != null)
            warningLabel.text = fadec.warning ?? "";

        // Color limits
        if (tgtFill != null)
            tgtFill.style.backgroundColor = fadec.tgt > 802f ? Color.red : (fadec.tgt > 716f ? Color.yellow : new Color(0f, 1f, 0.25f));
        if (trqFill != null)
            trqFill.style.backgroundColor = fadec.torque > 112f ? Color.red : (fadec.torque > 100f ? Color.yellow : new Color(0f, 1f, 0.25f));
    }
}
