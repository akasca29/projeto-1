using UnityEngine;
using UnityEngine.InputSystem;

public class movimento : MonoBehaviour
{
    public float jumpForcePublic = 10;
    private float jumpForcePrivate = 5;

    public float playerSpeed;

    public Rigidbody2D rb;

    private NewActions playerAction;

    public Vector2 moveDirections;

    [SerializeField] private Animator playerAnimation;

    [SerializeField] private AudioSource audioSourcePlayer;

    [SerializeField] private AudioClip sfxJump;

    [SerializeField] private AudioClip sfxOnGround;


    void Awake()
    {
        playerAction = new NewActions();

        playerAction.player.pular.performed += Jump;
    }

    private void OnEnable()
    {
        playerAction.Enable();
    }

    private void OnDisable()
    {
        playerAction.Disable();
    }
    void FixedUpdate()
    {
        moveDirections = playerAction.player.mover.ReadValue<Vector2>();

        transform.Translate(moveDirections * playerSpeed * Time.deltaTime);

        if (moveDirections.x != 0)
        {
            playerAnimation.SetInteger("andando", 1);
        }
        else
        {
            playerAnimation.SetInteger("andando", 0);
        }

        if (moveDirections.y != 0)
        {
            playerAnimation.SetInteger("pulando", 1);
        }
        else
        {
            playerAnimation.SetInteger("pulando", 0);
        }

    }

    private void Jump(InputAction.CallbackContext ctx)
    {
        rb.AddForce(Vector2.up * jumpForcePublic, ForceMode2D.Impulse);
       
        audioSourcePlayer.PlayOneShot(sfxJump);

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            audioSourcePlayer.PlayOneShot(sfxOnGround);
        }
    }
}
