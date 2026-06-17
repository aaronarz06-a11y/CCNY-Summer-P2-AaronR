using UnityEngine;

public class FlyingE : MonoBehaviour
{
    public float speed = 2f;
    public float dashDistance = 3f;
    public float dashSpeed = 10f;
    public bool charging;
    public float chargeTimer;
    public float chargeLength = 2f;
    public float attackTimer;
    public int damage = 1;
    public int health = 5;
    public bool meleeImmune;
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

        //finds and moves to player (wASD movement)
        Vector2 moveDirection = (player.position - transform.position).normalized;
        RB.linearVelocity = moveDirection * speed;

        //checks for player and starts to attack
        if (Vector2.Distance(transform.position, player.position) < dashDistance)
        {
            charging = true;
            chargeTimer = chargeLength;
            meleeImmune = true;
        }
    }

    //damage
    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        Destroy(gameObject);
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        //checks for player and if attacking player gets damaged
        if (collision.gameObject.CompareTag("Player") && attackTimer > 0)
        {
            Player player = collision.gameObject.GetComponent<Player>();
            if (player != null)
            player.TakeDamage(damage);
        }
    }
}