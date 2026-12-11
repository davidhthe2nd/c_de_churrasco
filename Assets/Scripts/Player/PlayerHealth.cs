using System;
using Unity.VisualScripting;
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
    //public event Action Died;

    //darkness sound
    [SerializeField] AudioClip darknessAwarded;

    //Event for the darkness visual effect
    public event Action DarknessIncreased;

    //Mansion door key
    [SerializeField] public bool hasKey = false;

    void Awake() => Hearts = maxHearts;

    public void AddDarkness(int amount)
    {
        int before = Darkness;
        Darkness = Mathf.Clamp(Darkness + amount, 0, maxDarkness);
        if (Darkness > before) {
            DarknessIncreased?.Invoke();
            AudioDirector.Instance.PlaySfx(darknessAwarded);
        } 
        Changed?.Invoke();
        if (Darkness == maxDarkness) DarknessFull?.Invoke();
    }

    //Deprecated for the jam, no combat so no hits
    //public void TakeHit()
    //{
    //    if (Hearts <= 0) return;
    //    Hearts--;
    //    Changed?.Invoke();
    //    if (Hearts == 0) Die();
    //}

    //Deprecated for the jam
    //public void Die() => Died?.Invoke();

    [ContextMenu("Debug: +1 darkness")]
    void DebugAddDarkness() => AddDarkness(1);

    [ContextMenu("Debug: +3 darkness")]
    void DebugAdd3Darkness() => AddDarkness(3);

    [ContextMenu("Debug: +5 darkness")]
    void DebugAdd5Darkness() => AddDarkness(5);

    [ContextMenu("Debug: +6 darkness")]
    void DebugAdd6Darkness() => AddDarkness(6);
}