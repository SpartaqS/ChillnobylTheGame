using UnityEngine;

public class ReactorPower : MonoBehaviour
{
    [SerializeField] float powerPerFuelRodPerSecond = 1f;
    [Header("Current power (debug only)")]
    [SerializeField] float powerGenerated = 0f;

    public float GetPower()
    {
        return powerGenerated;
    }

    public void IncreasePower(float reactorInfluence)
    {
        powerGenerated += reactorInfluence * powerPerFuelRodPerSecond;
    }
}
