using UnityEngine;
using UnityEngine.InputSystem;   // NEW input system
//using UnityEvent
using UnityEngine.Events;
using UnityEngine.UI;

public class move_directionscript : MonoBehaviour
{
    [field:SerializeField]
    public UnityEvent OnCollect { get; set; }

    [field: SerializeField]
    public UnityEvent OnHitEnemy { get; set; }

    [field: SerializeField]
    public UnityEvent OnDeath { get; set; }


    public float speed = 5f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private bool hasIsFlyingParameter = false;
    private bool canRest = false;
    private Vector2 mobileInput = Vector2.zero;
    public bool lockRestZoneMovement = true;
    public AudioSource flyingSound;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (animator != null)
        {
            foreach (AnimatorControllerParameter parameter in animator.parameters)
            {
                if (parameter.name == "isFlying" && parameter.type == AnimatorControllerParameterType.Bool)
                    hasIsFlyingParameter = true;
            }
        }
    }

    void Update()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                input.x = -1;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                input.x = 1;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                input.y = 1;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                input.y = -1;
        }

        // ANDROID OPTIONAL CONTROLS:
        // A UI joystick can set mobileInput, while keyboard still works in the editor.
        if (mobileInput != Vector2.zero)
            input = mobileInput;

        // When resting on a nest/tree, only allow the bird to take off upward.
        if (lockRestZoneMovement && canRest)
        {
            if (input.y > 0)
                input = Vector2.up;
            else
                input = Vector2.zero;
        }

        // Flip the bird so it faces the horizontal movement direction.
        if (input.x > 0)
            spriteRenderer.flipX = true;
        else if (input.x < 0)
            spriteRenderer.flipX = false;

        bool isFlying = input != Vector2.zero || !canRest;

        if (animator != null && hasIsFlyingParameter)
            animator.SetBool("isFlying", isFlying);

        rb.linearVelocity = input * speed;
    }

    public void SetCanRest(bool value)
    {
        canRest = value;
    }

    // ANDROID OPTIONAL CONTROLS:
    // SimpleSwipeJoystick calls this with a direction from -1 to 1.
    public void SetMobileInput(Vector2 input)
    {
        mobileInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void ClearMobileInput()
    {
        mobileInput = Vector2.zero;
    }

    public void StartFlyingSound()
    {
        if (flyingSound != null && !flyingSound.isPlaying)
            flyingSound.Play();
    }

    public void StopFlyingSound()
    {
        if (flyingSound != null && flyingSound.isPlaying)
            flyingSound.Stop();
    }
}
