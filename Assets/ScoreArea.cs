using UnityEngine;

public class ScoreArea : MonoBehaviour
{
    public GameObject[] enemies;
    public Transform[] spawnPoints;
    public int maxEnemies = 5;
    public int currentEnemies;
    public float enemyTimer = 3f;
    public bool activeZone;
    public bool enemyOn;
    public bool playerInside;
    public float timer = 1f;
    public GameManager GM;
    public SpriteRenderer SR;

    void Start()
    {
        SR = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        //Colors for zones
        if (activeZone)
        {
            if (enemyOn)
            SR.color = Color.red;
            else
            SR.color = Color.green;
        }
        else
        {
            SR.color = Color.gray;
        }

        //checks for active zone, player and no enemy
        if (activeZone && playerInside && !enemyOn)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                //increase score and time until time ends
                GM.score++;
                GM.gameTimer += 5f;
                Debug.Log(GM.score);
                timer = 1f;
            }
        }

        if (activeZone && playerInside)
        {
            enemyTimer -= Time.deltaTime;
            //if timer isfinished and the max hasn't been hit a random enemy is spawned at a random point
            if (enemyTimer <= 0 && currentEnemies < maxEnemies)
            {
                int randomEnemy = Random.Range(0, enemies.Length);
                int randomPoint = Random.Range(0, spawnPoints.Length);

                //spwans
                Instantiate(enemies[randomEnemy], spawnPoints[randomPoint].position, Quaternion.identity);
                currentEnemies++;
                enemyTimer = 3f;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        playerInside = true;

        if (other.CompareTag("Enemy"))
        enemyOn = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        playerInside = false;

        if (other.CompareTag("Enemy"))
        enemyOn = false;
    }
}