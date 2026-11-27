using UnityEngine;

/// <summary>
/// Cycles through real OH-58D authorized weapons loadouts.
/// Press L to cycle. Attach to the helicopter.
/// </summary>
public class LoadoutSystem : MonoBehaviour
{
    [System.Serializable]
    public class Loadout
    {
        public string name;
        public string left;
        public string right;
    }

    public Loadout[] configs = new Loadout[]
    {
        new Loadout { name = "Clean", left = "", right = "" },
        new Loadout { name = "7x Hydra / 7x Hydra", left = "7x Hydra", right = "7x Hydra" },
        new Loadout { name = "Hellfire / Hellfire", left = "Hellfire", right = "Hellfire" },
        new Loadout { name = "Hellfire / 7x Hydra", left = "Hellfire", right = "7x Hydra" },
        new Loadout { name = ".50 cal / 7x Hydra", left = ".50 cal", right = "7x Hydra" },
        new Loadout { name = ".50 cal / Hellfire", left = ".50 cal", right = "Hellfire" },
        new Loadout { name = "2x Hellfire / 7x Hydra", left = "2x Hellfire", right = "7x Hydra" },
        new Loadout { name = "7x Hydra / 2x Hellfire", left = "7x Hydra", right = "2x Hellfire" },
        new Loadout { name = ".50 cal / 2x Hellfire", left = ".50 cal", right = "2x Hellfire" },
        new Loadout { name = "2x Hellfire / 2x Hellfire", left = "2x Hellfire", right = "2x Hellfire" },
    };

    public int index = 0;
    public string currentName = "Clean";

    public void Cycle()
    {
        index = (index + 1) % configs.Length;
        currentName = configs[index].name;
        Debug.Log("Loadout: " + currentName);
    }

    public Loadout Current => configs[index];
}
