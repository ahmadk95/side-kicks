using System;
using System.Collections;
using UnityEngine;

public class PetStatusService : MonoBehaviour
{
    [SerializeField] public PetConfig config;

    public event Action<float, float, float, float> OnStatsChanged;

    private float hunger;
    private float energy;
    private float happiness;
    private float cleanliness;
    private bool isSleeping;

    private void Awake()
    {
        hunger = energy = happiness = cleanliness= config.maxStat;
    }

    private void OnEnable() => StartCoroutine(TickLoop());
    private void OnDisable() => StopAllCoroutines();

    private IEnumerator TickLoop()
    {
        var wait = new WaitForSeconds(config.tickInterval);
        while (true)
        {
            if (!isSleeping)
            {
                hunger = Mathf.Max(0, hunger - config.hungerDecay * config.tickInterval);
                energy = Mathf.Max(0, energy - config.energyDecay * config.tickInterval);
                happiness = Mathf.Max(0, happiness - config.happinessDecay * config.tickInterval);
                cleanliness = Mathf.Max(0, cleanliness - config.cleanlinessDecay * config.tickInterval);
            }
            else
            {
                energy = Mathf.Min(config.maxStat, energy + config.sleepRecovery * config.tickInterval);
                hunger = Mathf.Max(0, hunger - config.hungerDecay * config.tickInterval);
            }

            OnStatsChanged?.Invoke(hunger, energy, happiness,cleanliness);
            yield return wait;
        }
    }

    // ✅ Public APIs called by actions
    public void Feed() => hunger = Mathf.Min(config.maxStat, hunger + config.feedAmount);

    public bool TryPlay()
    {
        if (energy < config.playEnergyCost) return false;
        energy -= config.playEnergyCost;
        happiness = Mathf.Min(config.maxStat, happiness + config.playHappiness);
        return true;
    }

    public void Clean() =>  cleanliness = Mathf.Min(config.maxStat, cleanliness + config.cleanAmount); // fixed ✅

    public void Sleep(bool value) => isSleeping = value;

    // Expose readonly properties
    public float Hunger => hunger;
    public float Energy => energy;
    public float Happiness => happiness;
    
    public float Cleanliness => cleanliness; 
    public bool IsSleeping => isSleeping;
}
