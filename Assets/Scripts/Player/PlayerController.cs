using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 0.1f;
    InputAction moveAction;
    InputAction aAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("GB/Move");
        aAction = InputSystem.actions.FindAction("GB/A");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 move = moveAction.ReadValue<Vector2>();

        transform.Translate(move * speed * Time.deltaTime);
    }
}
