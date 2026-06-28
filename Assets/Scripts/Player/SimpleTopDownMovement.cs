using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SimpleTopDownMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 6f;

    Rigidbody2D body;
    Vector2 input;

    void Awake()
    {
        moveSpeed = PlayerVisualSettings.MoveSpeed;
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
    }

    void Update()
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 1f)
            input.Normalize();
    }

    void FixedUpdate()
    {
        body.velocity = input * moveSpeed;
    }
}
