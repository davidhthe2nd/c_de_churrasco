using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 2f;
    InputAction moveAction;
    InputAction aAction;
    Vector2 move;
    Rigidbody2D rb;

    //Interacting with things
    [SerializeField] float talkRadius = 1f;
    [SerializeField] LayerMask interactableMask;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("GB/Move");
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("GB/Move");
        aAction = InputSystem.actions.FindAction("GB/A");
    }

    // Update is called once per frame
    void Update()
    {
        if (GameState.Current != GameState.Mode.Exploring) {
            move = Vector2.zero;
            return;
        }
        if (aAction.WasPressedThisFrame() && Time.frameCount != GameState.dialogueClosedFrame)
            TryInteract();
        move = moveAction.ReadValue<Vector2>();
        transform.Translate(move * speed * Time.deltaTime);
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
        rb.linearVelocity = move * speed;
    }

    //OnDrawGizmo to display the player's interaction radius
    void OnDrawGizmosSelected() => Gizmos.DrawWireSphere(transform.position, talkRadius);
}
