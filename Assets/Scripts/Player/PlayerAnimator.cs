using UnityEngine;

// Turns PlayerController's facing/moving state into Animator parameters.
// Same script for the Past and Present players: only the Animator Controller differs.
[RequireComponent(typeof(PlayerController))]
public class PlayerAnimator : MonoBehaviour
{
    // Leave empty to use the Animator on this object or on a child
    [SerializeField] Animator animator;

    PlayerController controller;

    static readonly int FaceX = Animator.StringToHash("FaceX");
    static readonly int FaceY = Animator.StringToHash("FaceY");
    static readonly int IsMoving = Animator.StringToHash("IsMoving");

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>(); // also finds one on this object
    }

    void Update()
    {
        animator.SetFloat(FaceX, controller.Facing.x);
        animator.SetFloat(FaceY, controller.Facing.y);
        animator.SetBool(IsMoving, controller.IsMoving);
    }
}