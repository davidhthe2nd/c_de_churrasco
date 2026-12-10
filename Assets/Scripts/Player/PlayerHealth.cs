using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHearts = 2;
    [SerializeField] int maxDarkness = 6;

    public int Hearts { get; private set; }
    public int Darkness { get; private set; }
    public int MaxHearts => maxHearts;
    public int MaxDarkness => maxDarkness;

    // HUD and clues listen to this
    public event Action Changed;        
    //Allows to summon the final boss
    public event Action DarknessFull;
    //what happens when you die?
    public event Action Died;

    void Awake() => Hearts = maxHearts;

    public void AddDarkness(int amount)
    {
        Darkness = Mathf.Clamp(Darkness + amount, 0, maxDarkness);
        Changed?.Invoke();
        if (Darkness == maxDarkness) DarknessFull?.Invoke();
    }

    public void TakeHit()
    {
        if (Hearts <= 0) return;
        Hearts--;
        Changed?.Invoke();
        if (Hearts == 0) Die();
    }

    public void Die() => Died?.Invoke();

    [ContextMenu("Debug: +1 darkness")]
    void DebugAddDarkness() => AddDarkness(1);
}