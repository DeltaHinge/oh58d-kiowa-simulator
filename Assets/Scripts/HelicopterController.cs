using UnityEngine;

/// <summary>
/// Helicopter flight controller.
/// Cyclic, collective, and pedals drive attitude and translation.
/// Lift comes from FADEC Nr and collective demand.
/// </summary>
[RequireComponent(typeof(FadecController))]
public class HelicopterController : MonoBehaviour
{
    public FadecController fadec;

    [Header("Rates")]
    public float pitchRate = 0.8f;
    public float rollRate = 0.9f;
    public float yawRate = 0.7f;
    public float damping = 1.5f;

    [Header("State")]
    public Vector3 velocity;
    public float pitch, roll, yaw;

    private float pitchVel, rollVel, yawVel;

    void Awake()
    {
        if (fadec == null) fadec = GetComponent<FadecController>();
    }

    public void ApplyInputs(float cyclicPitch, float cyclicRoll, float pedal, float dt)
    {
        // Attitude rates
        pitchVel += (cyclicPitch * pitchRate - pitchVel * damping) * dt;
        rollVel += (cyclicRoll * rollRate - rollVel * damping) * dt;
        yawVel += (pedal * yawRate - yawVel * 1.2f) * dt;

        pitch += pitchVel * dt;
        roll += rollVel * dt;
        yaw += yawVel * dt;

        pitch *= 0.98f;
        roll *= 0.98f;

        transform.rotation = Quaternion.Euler(pitch * Mathf.Rad2Deg, yaw * Mathf.Rad2Deg, -roll * Mathf.Rad2Deg);

        // Lift from collective and Nr
        float nrFactor = fadec.GetLiftFactor();
        float lift = (fadec.collective - 0.28f) * 26f * nrFactor;

        // Ground effect
        float agl = transform.position.y;
        if (agl < 8f && agl > 0f)
            lift *= 1f + (1f - agl / 8f) * 0.35f;

        // Effective translational lift
        float fwdSpeed = Vector3.Dot(velocity, transform.forward);
        if (fwdSpeed > 8f && fwdSpeed < 45f)
            lift *= 1f + (fwdSpeed - 8f) * 0.008f;

        // VRS
        float descent = -velocity.y;
        if (fwdSpeed < 12f && descent > 6f && fadec.collective > 0.25f)
        {
            float vrs = Mathf.Min(1f, (descent - 6f) / 10f);
            lift *= (1f - vrs * 0.6f);
            if (string.IsNullOrEmpty(fadec.warning)) fadec.warning = "VRS";
        }

        // Acceleration
        Vector3 accel = Vector3.up * (lift - 9.8f);
        accel += transform.forward * (pitch * 18f);
        accel += transform.right * (-roll * 16f);
        accel += -velocity * 0.15f;

        velocity += accel * dt;
        transform.position += velocity * dt;

        // Ground collision
        if (transform.position.y < 1.2f)
        {
            transform.position = new Vector3(transform.position.x, 1.2f, transform.position.z);
            velocity.y = Mathf.Max(0f, velocity.y);
            velocity *= 0.7f;
        }
    }
}
