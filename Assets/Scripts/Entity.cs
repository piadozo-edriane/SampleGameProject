using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Animator anim;
    public bool isMoving;
    protected Rigidbody2D rb;
    protected Collider2D coll;
    protected int facingDir = 1;
    protected SpriteRenderer sr;
    [SerializeField] protected float moveSpeed = 3.5f;

    private float xInput;
    [SerializeField] private float jumpForce = 5f;
    public bool facingRight = true;

    [Header("Attak Details")]
    [SerializeField] protected float attackRadius;
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask whatIsTarget;

    [Header("Collision Details")]
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private bool isGrounded;
    [SerializeField] private LayerMask whatIsGround;

    protected bool canMove = true;
    private bool canJump = true;

    [Header("Health Details")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int currentHealth;
    [SerializeField] private Material damageMaterial;
    [SerializeField] private Material originalMaterial;
    private Coroutine damageFeedBackCoroutine;
    [SerializeField] private float damageFeedBackDuration = .2f;


    public void enabledJumpAndMovement(bool enable)
    {
        canMove = enable;
        canJump = enable;
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        coll = GetComponent<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material; 
        currentHealth = maxHealth;
    }


    void Start()
    {
        Debug.Log("Test from Github");
    }
    protected virtual void Update()
    {
        JumpCollision();
        HandleInput();
        MovementFunctionality();
        MovingAnimationMethod();
        characterFlip();
    }

    protected virtual void MovingAnimationMethod()
    {
        anim.SetFloat("xVelocity", rb.linearVelocity.x);

        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        anim.SetBool("isGrounded", isGrounded);

    }

    public void DamageEnemies()
    {
        Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsTarget);

        foreach (Collider2D enemy in enemyColliders)
        {
            Entity entityTarget = enemy.GetComponent<Entity>();
            entityTarget.TakeDamage();
        }
    }

    public void TakeDamage()
    {
        currentHealth = currentHealth - 1;
        DamageFeedBack();
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void DamageFeedBack()
    {
        if (damageFeedBackCoroutine != null)
            StopCoroutine(damageFeedBackCoroutine);
        damageFeedBackCoroutine = StartCoroutine(DamageFeedBackCor());
    }

    private IEnumerator DamageFeedBackCor()
    {
        sr.material = damageMaterial;
        yield return new WaitForSeconds(damageFeedBackDuration);
        sr.material = originalMaterial;
    }

    protected virtual void Die()
    {
        anim.enabled = false;
        coll.enabled = false;

        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);

        Destroy(gameObject, 3);
        GameOver();
    }

    private static void GameOver()
    {
        UI.instance.EnableGameOverUI();
    }

    private void HandleInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space))
        {
            JumpFunctionaltiy();
        }

        if (Input.GetKeyDown(KeyCode.J))
            AttemptToAttack();
    }

    protected virtual void AttemptToAttack()
    {
        if (isGrounded)
        {
            anim.SetTrigger("attackTrigger");
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    private void JumpFunctionaltiy()
    {
        if (isGrounded && canJump)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

    }

    protected virtual void JumpCollision()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
    }
    protected virtual void MovementFunctionality()
    {
        if (canMove)
            rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);

        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    protected virtual void characterFlip()
    {
        if (rb.linearVelocity.x > 0 && facingRight == false)
        {
            Flip();
        }
        else if (rb.linearVelocity.x < 0 && facingRight == true)
        {
            Flip();
        }
    }
    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
        facingDir *= -1;
    }

    private void OnDrawGizmos() // Allows you visualy see on the screen, it will only draw a line
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance));

        if (attackPoint != null)
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
