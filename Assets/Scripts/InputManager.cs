using UnityEngine;

/// <summary>
/// Input handler. Maps keyboard to cyclic, collective, pedals, and loadout cycle.
/// </summary>
public class InputManager : MonoBehaviour
{
    public HelicopterController heli;
    public FadecController fadec;
    public LoadoutSystem loadout;

    public float collectiveSpeed = 0.35f;

    void Update()
    {
        if (heli == null || fadec == null) return;

        float dt = Time.deltaTime;

        // Collective
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            fadec.SetCollective(fadec.collective + dt * collectiveSpeed);
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
            fadec.SetCollective(fadec.collective - dt * collectiveSpeed);

        // Cyclic and pedals
        float cyclicPitch = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
        float cyclicRoll = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
        float pedal = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);

        heli.ApplyInputs(cyclicPitch, cyclicRoll, pedal, dt);
        fadec.UpdateEngine(dt);

        // Loadout cycle
        if (Input.GetKeyDown(KeyCode.L) && loadout != null)
            loadout.Cycle();
    }
}