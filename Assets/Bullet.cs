using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 15f;

    void Start()
    {
        //shoots the bullet and destroys it after 3s
        GetComponent<Rigidbody2D>().linearVelocity = transform.right * speed;
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //damage
        FlyingE flyingEnemy = other.GetComponent<FlyingE>();
        
        if (flyingEnemy != null)
        {
            flyingEnemy.TakeDamage(1);
            Destroy(gameObject);
        }
        
        GroundedE groundEnemy = other.GetComponent<GroundedE>();
        
        if (groundEnemy != null)
        {
            groundEnemy.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}