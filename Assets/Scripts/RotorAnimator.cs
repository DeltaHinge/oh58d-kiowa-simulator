using UnityEngine;

/// <summary>
/// Spins the main and tail rotors based on Nr.
/// </summary>
public class RotorAnimator : MonoBehaviour
{
    public FadecController fadec;
    public Transform mainRotor;
    public Transform tailRotor;
    public float mainSpeed = 800f;
    public float tailSpeed = 1200f;

    void Update()
    {
        if (fadec == null) return;
        float nr = fadec.nr / 100f;
        if (mainRotor) mainRotor.Rotate(0, mainSpeed * nr * Time.deltaTime, 0);
        if (tailRotor) tailRotor.Rotate(tailSpeed * nr * Time.deltaTime, 0, 0);
    }
}
