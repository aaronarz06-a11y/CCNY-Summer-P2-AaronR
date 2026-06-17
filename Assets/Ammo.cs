using UnityEngine;
using System.Collections;

public class Ammo : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //when colliding with player ammo refills and starts respawning the gameobject
        if (collision.CompareTag("Player"))
        {
            Weapons weapon = collision.GetComponentInChildren<Weapons>();

            if (weapon != null)
                weapon.ammo = weapon.maxAmmo;

            StartCoroutine(RespawnAmmo());
        }
    }

    //for 30 sec ammo is turned off then returns
    IEnumerator RespawnAmmo()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
        yield return new WaitForSeconds(30);
        GetComponent<SpriteRenderer>().enabled = true;
        GetComponent<Collider2D>().enabled = true;
    }
}