using UnityEngine;
using UnityEngine.InputSystem; // read Keyboard

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpPower = 5f;
    private Rigidbody2D rb;
    private bool isGrounded;

    void Start()
    {
        // 你的代码：找 Rigidbody
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 你的代码：算 dir
        float dir = 0;
        if (Keyboard.current.dKey.isPressed) {
            dir += 1;
        }
        if (Keyboard.current.aKey.isPressed) {
            dir -= 1;
        }
        // 你的代码：设定速度
        rb.linearVelocity = new Vector2(speed * dir, rb.linearVelocity.y);

        // my code: setting jump power
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded) {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
        }

    }

    // my code: limit player can only isGrounded to jump
    void OnCollisionEnter2D(Collision2D col) {
            isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D col) {
            isGrounded = false;
    }
}