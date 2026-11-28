using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class Player : MonoBehaviour
{
    public enum PlayerColor { Blue, Yellow }

    [SerializeField] PlayerColor color;
    [SerializeField] float speed = 6f;
    [SerializeField] float jumpSpeed = 13.2f;
    [SerializeField] float maxFallSpeed = 18f;
    [SerializeField] InputAction move;
    [SerializeField] InputAction jump;
    [SerializeField] AudioClip jumpSound;
    [SerializeField] Transform visual;


    private Animator animator;
    private SpriteRenderer sprite;

    Rigidbody2D body;
    BoxCollider2D box;
    float direction;
    bool jumpRequested;

    public PlayerColor Color => color;
    public Collider2D Collider => box;
    public bool Grounded { get; private set; }
    public bool ReadKeyboard { get; set; } = true;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        animator = visual.GetComponent<Animator>();
        sprite = visual.GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        move.Enable();
        jump.Enable();
    }

    void OnDisable()
    {
        move.Disable();
        jump.Disable();
    }

    void Update()
    {
        if (ReadKeyboard)
        {
            direction = move.ReadValue<float>();
            if (Mathf.Abs(direction) > 0.1f)
                sprite.flipX = direction < 0;

            if (jump.WasPressedThisFrame())
            {
                jumpRequested = true;
                animator.SetBool("isJump", true);
            }
        }

        bool walking = Grounded && Mathf.Abs(direction) > 0.1f;
        if (visual != null)
            visual.localPosition = Vector3.up * (walking ? Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 0.07f : 0f);

        animator.SetBool("isWalking", walking);
    }

    void FixedUpdate()
    {
        var velocity = body.linearVelocity;
        velocity.x = direction * speed;

        bool settled = Grounded && velocity.y <= 0.5f;

        if (jumpRequested && settled)
        {
            velocity.y = jumpSpeed;
            Grounded = false;
        }
        animator.SetBool("isJump", false);
        jumpRequested = false;

        velocity.y = Mathf.Max(velocity.y, -maxFallSpeed);
        body.linearVelocity = velocity;
    }

    public void Victory()
    {
        ReadKeyboard = false;
        jumpRequested = false;
        if (animator != null) animator.SetBool("isVictory", true);
    }
}