using UnityEngine;

public class MeleeBall : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        //when tocuhing enemies they take 2 damage
        FlyingE flyingEnemy = other.GetComponent<FlyingE>();

        if (flyingEnemy != null)
        flyingEnemy.TakeDamage(2);

        GroundedE groundEnemy = other.GetComponent<GroundedE>();

        if (groundEnemy != null)
        groundEnemy.TakeDamage(2);
    }
}