using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy_Movement : MonoBehaviour
{
    [Header("Параметры")]
    public float speed = 3f;
    public float attackRange = 2f;

    [SerializeField] private int facingDirection = -1;
    private EnemyState enemyState;

    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        rb.gravityScale = 0f;
        rb.linearDamping = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Vector3 ls = transform.localScale;
        if (facingDirection > 0 && ls.x < 0) ls.x = -ls.x;
        if (facingDirection < 0 && ls.x > 0) ls.x = -ls.x;
        transform.localScale = ls;

        ChangeState(EnemyState.Idle);
    }

    void FixedUpdate()
    {
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetFloat("speed", 0f);
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        switch (enemyState)
        {
            case EnemyState.Attacking:
                rb.linearVelocity = Vector2.zero;
                anim.SetFloat("speed", 0f);

                if (dist > attackRange)
                    ChangeState(EnemyState.Chasing);
                break;

            case EnemyState.Chasing:

                if (dist <= attackRange)
                {
                    ChangeState(EnemyState.Attacking);
                    rb.linearVelocity = Vector2.zero;
                    anim.SetFloat("speed", 0f);
                    break;
                }

                float dx = player.position.x - transform.position.x;
                if ((dx > 0f && facingDirection == -1) ||
                    (dx < 0f && facingDirection == 1))
                    Flip();

                Vector2 dir = (player.position - transform.position).normalized;
                rb.linearVelocity = dir * speed;

                anim.SetFloat("speed", rb.linearVelocity.magnitude);
                break;

            case EnemyState.Idle:
            default:
                rb.linearVelocity = Vector2.zero;
                anim.SetFloat("speed", 0f);

                if (dist <= attackRange)
                    ChangeState(EnemyState.Attacking);
                else
                    ChangeState(EnemyState.Chasing);
                break;
        }
    }

    void Flip()
    {
        facingDirection *= -1;
        Vector3 ls = transform.localScale;
        ls.x *= -1f;
        transform.localScale = ls;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            player = col.transform;
            ChangeState(EnemyState.Chasing);
        }
    }

    void ChangeState(EnemyState newState)
    {
        enemyState = newState;

        if (anim == null) return;

        // Убираем старые флаги
        anim.SetBool("isAttacking", false);

        switch (enemyState)
        {
            case EnemyState.Attacking:
                anim.SetBool("isAttacking", true);
                break;
        }
    }

    public void OnAttackAnimationFinished()
    {
        if (player == null)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist > attackRange)
            ChangeState(EnemyState.Chasing);
        else
            ChangeState(EnemyState.Attacking);
    }
}

public enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
}