using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 2f;
    InputAction moveAction;
    InputAction aAction;
    Vector2 move;
    Rigidbody2D rb;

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
        move = moveAction.ReadValue<Vector2>();
        transform.Translate(move * speed * Time.deltaTime);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = move * speed;
    }
}
