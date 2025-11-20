using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerControl : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 6f;
    [SerializeField] private Transform _spriteTranform;

    private Rigidbody2D rb;
    private InputSystem inputSystem;

    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();

        inputSystem = new InputSystem();
    }

    private void OnEnable()
    {
        inputSystem.Enable();
    }

    private void OnDisable()
    {
        inputSystem.Disable();
    }

    private void FixedUpdate()
    {
        UpdateMove();
        UpdateLook();
    }

    private void UpdateMove()
    {
        var input = inputSystem.Player.Move.ReadValue<Vector2>();
        input.Normalize();
        input *= _moveSpeed;

        Debug.Log(input);

        rb.linearVelocity = input;
    }
    
    private void UpdateLook()
    {
        var mouseWorldPos = Camera.main.ScreenToWorldPoint(inputSystem.Player.Mouse.ReadValue<Vector2>());

        Vector2 direction = mouseWorldPos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _spriteTranform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
    }
}
