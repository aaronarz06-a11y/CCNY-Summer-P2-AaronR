using UnityEngine;

public class GroundedE : MonoBehaviour
{
    public float speed = 2f;
    public float jumpForce = 8f;
    public float immuneTimer;
    public float dashDistance = 3f;
    public float dashSpeed = 10f;
    public float chargeTimer;
    public float chargeLength = 2f;
    public float attackTimer;
    public bool grounded;
    public bool enemyClimb;
    public bool meleeImmune;
    public bool charging;
    public int damage = 1;
    public int health = 5;
    public Transform player;
    public Rigidbody2D RB;

    void Start()
    {
        //finds player
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        //checks for player
        if (player == null) return;
        
        //when charging movement stops and countdown starts
        if (charging)
        {
            RB.linearVelocity = Vector2.zero;
            chargeTimer -= Time.deltaTime;

            //when charging enemy finds player, moves and can damage player
            if (chargeTimer <= 0)
            {
                Vector2 direction = (player.position - transform.position).normalized;
                RB.linearVelocity = direction * dashSpeed;
                attackTimer = 0.2f;
                charging = false;
            }
            
            return;
        }
        
        if (attackTimer > 0)
        {
            //ends attack time and effects
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
            meleeImmune = false;
            return;
        }
        
        if (enemyClimb)
        {
            //finds and moves to player (WASD movement)
            Vector2 direction = (player.position - transform.position).normalized;
            RB.linearVelocity = direction * speed;
        }
        
        else
        {
            //limited movement
            Vector2 vel = RB.linearVelocity;
            if (player.position.x < transform.position.x)
            vel.x = -speed;
            if (player.position.x > transform.position.x)
            vel.x = speed;
            RB.linearVelocity = vel;
            if (player.position.y > transform.position.y + 1f && grounded)
            RB.linearVelocity = new Vector2(RB.linearVelocity.x, jumpForce);
        }
        
        //checks for player and starts to attack
        if (Vector2.Distance(transform.position, player.position) < dashDistance)
        {
            charging = true;
            chargeTimer = chargeLength;
            meleeImmune = true;
        }
    }

    //if on ground jump
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        grounded = true;
        
        //checks for player and if attacking player gets damaged
        if (collision.gameObject.CompareTag("Player") && attackTimer > 0)
        {
            Player player = collision.gameObject.GetComponent<Player>();
            if (player != null)
            player.TakeDamage(damage);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        grounded = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Climbable"))
        enemyClimb = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Climbable"))
        enemyClimb = false;
    }

    //damage
    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        Destroy(gameObject);
    }
}