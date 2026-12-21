using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Was 2, but the old Translate line was also moving the player, so the real speed was about double.
    // With physics as the only mover, ~4 feels the same as before.
    public float speed = 4f;
    InputAction moveAction;
    InputAction aAction;
    Vector2 move;
    Rigidbody2D rb;

    // Read by PlayerAnimator (and anything else that needs to know where the player looks)
    public Vector2 Facing { get; private set; } = Vector2.down;
    public bool IsMoving { get; private set; }

    //Interacting with things
    [SerializeField] float talkRadius = 1f;
    [SerializeField] LayerMask interactableMask;

    //Sliding camera (optional: the Present scene has no RoomCamera)
    [SerializeField] RoomCamera roomCamera;

    bool IsSliding => roomCamera != null && roomCamera.IsSliding;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("GB/Move");
        aAction = InputSystem.actions.FindAction("GB/A");
    }

    void Update()
    {
        if (GameState.Current != GameState.Mode.Exploring)
        {
            move = Vector2.zero;
            // Keep the walk animation playing while the camera slides between rooms
            IsMoving = IsSliding;
            return;
        }
        if (aAction.WasPressedThisFrame() && Time.frameCount != GameState.dialogueClosedFrame)
            TryInteract();
        move = moveAction.ReadValue<Vector2>();
        UpdateFacing();
    }

    // 4-direction facing from the input. Keeps the last facing when the stick is released.
    void UpdateFacing()
    {
        IsMoving = move.sqrMagnitude > 0.01f;
        if (!IsMoving) return;

        float ax = Mathf.Abs(move.x);
        float ay = Mathf.Abs(move.y);

        if (ax > ay)
            Facing = new Vector2(Mathf.Sign(move.x), 0f);
        else if (ay > ax)
            Facing = new Vector2(0f, Mathf.Sign(move.y));
        else
        {
            // Exact diagonal (keyboard): keep the current facing if that key is still held,
            // so the sprite doesn't flicker between two directions
            if (Facing.x != 0f && Mathf.Sign(move.x) == Facing.x) return;
            if (Facing.y != 0f && Mathf.Sign(move.y) == Facing.y) return;
            Facing = new Vector2(0f, Mathf.Sign(move.y));
        }
    }

    //Allowing us to interact with NPCs, potentially letters later on
    void TryInteract()
    {
        Collider2D hit = Physics2D.OverlapCircle(rb.position, talkRadius, interactableMask);
        if (hit != null && hit.TryGetComponent(out IInteractable target))
            target.Interact(transform);
    }

    private void FixedUpdate()
    {
        //Making the player move naturally with the sliding camera
        if (IsSliding)
        {
            rb.linearVelocity = roomCamera.SlideDirection * 2f;
            return;
        }
        rb.linearVelocity = move * speed;
    }

    //OnDrawGizmo to display the player's interaction radius
    void OnDrawGizmosSelected() => Gizmos.DrawWireSphere(transform.position, talkRadius);
}