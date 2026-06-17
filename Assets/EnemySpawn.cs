using UnityEngine;

public class EnemieSpawn : MonoBehaviour
{
    public GameObject[] enemies;
    public float cooldown = 10f;
    public bool ready = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        //if player touches the gameobject when not on cooldown
        if (other.CompareTag("Player") && ready)
        {
            //a random enemy is picked and spawned, cooldown begins
            int randomEnemy = Random.Range(0, enemies.Length);
            Instantiate(enemies[randomEnemy], transform.position, Quaternion.identity);
            ready = false;
            Invoke("ResetSpawner", cooldown);
        }
    }

    void ResetSpawner()
    {
        ready = true;
    }
}
