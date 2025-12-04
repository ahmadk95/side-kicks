using UnityEngine;

[CreateAssetMenu(menuName = "VirtualPet/PetConfig")]
public class PetConfig : ScriptableObject
{
    public float maxStat = 100f;

    [Header("Decay rates (per second)")]
    public float hungerDecay = 0.02f;
    public float energyDecay = 0.01f;
    public float happinessDecay = 0.005f;
    public float cleanlinessDecay = 0.003f;

    [Header("Action values")]
    public float feedAmount = 25f;
    public float playHappiness = 20f;
    public float playEnergyCost = 10f;
    public float cleanHappiness = 15f;
    public float cleanAmount = 30f;
    public float sleepRecovery = 15f;

    
    [Header("Tick Settings")]
    public float tickInterval = 0.2f; // update every 0.2s
}
