using UnityEngine;

public class Weapons : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform player;
    public Transform meleeBall;
    public int ammo = 15;
    public int maxAmmo = 15;
    public float meleeSpeed = 10f;
    public float maxDistance = 3f;
    public float spinSpeed = 5000;
    public float spinAngle;
    public bool reachedTarget;

    void Update()
    {
        //finds the mouse
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        //calcutaes the angle from weapon to mouse
        float angle = Mathf.Atan2(mousePos.y - transform.position.y, mousePos.x - transform.position.x) * Mathf.Rad2Deg;
        //does the rotation
        transform.rotation = Quaternion.Euler(0, 0, angle);

        if (Input.GetMouseButtonDown(1) && ammo > 0)
        {
            Instantiate(bulletPrefab, transform.position, transform.rotation);
            ammo--;
        }

        if (Input.GetMouseButton(0))
        {
            //direction from player to mouse
            Vector3 direction = (mousePos - player.position).normalized;
            Vector3 targetPos;
            if (Vector3.Distance(player.position, mousePos) < maxDistance)
            targetPos = mousePos;
            
            else
            //where to stop the ball
            targetPos = player.position + direction * maxDistance;
            
            if (!reachedTarget)
            {
                //moves the ball
                meleeBall.position = Vector3.MoveTowards(meleeBall.position, targetPos, meleeSpeed * Time.deltaTime);
                if (Vector3.Distance(meleeBall.position, targetPos) < 0.1f)
                reachedTarget = true;
            }
            
            else
            {
                //rotation
                spinAngle += spinSpeed * Time.deltaTime;
                Vector3 offset = new Vector3(Mathf.Cos(spinAngle * Mathf.Deg2Rad), Mathf.Sin(spinAngle * Mathf.Deg2Rad), 0) * 0.5f;
                meleeBall.position = targetPos + offset;
            }
        }
        
        else
        {
            //returns the ball
            reachedTarget = false;
            meleeBall.position = Vector3.MoveTowards(meleeBall.position, player.position, meleeSpeed * Time.deltaTime);
        }
    }
}
