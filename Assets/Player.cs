using UnityEngine;

public class Player : MonoBehaviour
{
    public bool playerOn;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float dashSpeed = 100f;
    public float dashTimer = 0f;
    public float dashRechargeTime = 3f;
    public float dashRechargeTimer = 0f;
    public int dashesLeft = 1;
    public int facing = 1;
    public int jumpsLeft = 2;
    public int health = 1;
    public Rigidbody2D RB;
    public GameManager GM;

    void Start()
    {
        RB = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {   
        if (dashTimer > 0)
        {
            dashTimer -= Time.deltaTime;
            return;
        }

        //if you have no dashes a countdown to 0 starts and gives you a dash
        if (dashesLeft < 1)
        {
            dashRechargeTimer -= Time.deltaTime;
            if (dashRechargeTimer <= 0)
            dashesLeft = 1;
        }

        //types of movement
        Vector2 vel = RB.linearVelocity;
        if (playerOn)
        {
            RB.gravityScale = 0;
            vel.x = 0;
            vel.y = 0;
            if (Input.GetKey(KeyCode.W))
            vel.y = moveSpeed;
            if (Input.GetKey(KeyCode.S))
            vel.y = -moveSpeed;
            if (Input.GetKey(KeyCode.A))
            vel.x = -moveSpeed;
            if (Input.GetKey(KeyCode.D))
            vel.x = moveSpeed;
            RB.linearVelocity = vel;
        }
        else
        {
            RB.gravityScale = 3;
            vel.x = 0;

            if (Input.GetKey(KeyCode.A))
            {
                vel.x = -moveSpeed;
                facing = -1;
            }
            if (Input.GetKey(KeyCode.D))
            {
                vel.x = moveSpeed;
                facing = 1;
            }
            RB.linearVelocity = vel;
            
            if (Input.GetKeyDown(KeyCode.Space) && jumpsLeft > 0)
            {
                RB.linearVelocity = new Vector2(RB.linearVelocity.x, jumpForce);
                jumpsLeft--;
            }

            if (Input.GetKeyDown(KeyCode.LeftShift) && dashesLeft > 0)
            {
                RB.linearVelocity = new Vector2(facing * dashSpeed, RB.linearVelocity.y);
                dashesLeft--;
                dashRechargeTimer = dashRechargeTime;
            }
        }
    }

    //to know if player is on a ground tag
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            jumpsLeft = 2;
            dashesLeft = 1;
        }
    }

    //if the player is on something climbable other movement activates
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Climbable"))
         playerOn = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Climbable"))
        playerOn = false;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            GM.GameOver();
        }
    }
}

