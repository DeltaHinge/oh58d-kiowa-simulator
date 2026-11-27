using UnityEngine;

/// <summary>
/// OH-58D FADEC engine model.
/// Collective is power demand. System governs Nr by metering fuel.
/// Torque and TGT limiting cut fuel when limits are approached.
/// </summary>
public class FadecController : MonoBehaviour
{
    [Header("State")]
    public float collective = 0.35f;      // power demand 0-1
    public float nr = 100f;               // rotor RPM %
    public float ng = 65f;                // gas producer %
    public float tgt = 400f;              // turbine gas temp °C
    public float torque = 0f;             // mast torque %
    public float fuelFlow = 0.3f;         // 0-1 normalized

    [Header("Targets / Limits")]
    public float nrTarget = 100f;
    public float torqueLimit = 100f;
    public float tgtLimit = 716f;

    [Header("Tuning")]
    public float fuelResponse = 2.5f;
    public float ngResponse = 1.8f;
    public float torqueResponse = 3f;
    public float tgtResponse = 1.2f;

    public string warning = "";

    public void SetCollective(float value)
    {
        collective = Mathf.Clamp01(value);
    }

    public void UpdateEngine(float dt)
    {
        // Nr error drives fuel
        float nrError = nrTarget - nr;
        float fuelCmd = collective * 0.7f + nrError * 0.015f;

        // Torque limit
        if (torque > torqueLimit)
        {
            fuelCmd *= Mathf.Max(0.4f, 1f - (torque - torqueLimit) * 0.02f);
            if (torque > 112f) warning = "TRQ LIMIT";
        }

        // TGT limit
        if (tgt > tgtLimit)
        {
            fuelCmd *= Mathf.Max(0.4f, 1f - (tgt - tgtLimit) * 0.003f);
            if (tgt > 802f) warning = "TGT LIMIT";
        }

        fuelCmd = Mathf.Clamp(fuelCmd, 0.05f, 1f);
        fuelFlow = Mathf.Lerp(fuelFlow, fuelCmd, dt * fuelResponse);

        // Ng responds to fuel
        float ngTarget = 60f + fuelFlow * 45f;
        ng = Mathf.Lerp(ng, ngTarget, dt * ngResponse);

        // Torque from Ng and load
        float load = 0.3f + collective * 0.7f;
        float tqTarget = (ng / 100f) * load * 110f;
        torque = Mathf.Lerp(torque, tqTarget, dt * torqueResponse);

        // TGT from fuel and Ng
        float tgtTarget = 300f + fuelFlow * 500f + (ng - 60f) * 2f;
        tgt = Mathf.Lerp(tgt, tgtTarget, dt * tgtResponse);

        // Nr governing
        float powerIn = torque * 0.012f;
        float powerOut = 0.08f;
        nr += (powerIn - powerOut) * dt * 40f;
        nr = Mathf.Clamp(nr, 70f, 115f);

        if (warning == "TRQ LIMIT" && torque <= 112f) warning = "";
        if (warning == "TGT LIMIT" && tgt <= 802f) warning = "";
    }

    public float GetLiftFactor()
    {
        return Mathf.Max(0.3f, nr / 100f);
    }
}
