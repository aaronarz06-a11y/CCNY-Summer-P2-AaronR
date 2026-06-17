using UnityEngine;

public class Arrow : MonoBehaviour
{
    public Transform arrow;
    public GameManager GM;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GM != null)
        {
            //no activezone is found, loop begins going through each zone
            ScoreArea activeZone = null;
            for (int i = 0; i < GM.zones.Length; i++)
            {
                //finds the active zone
                if (GM.zones[i].activeZone)
                {
                    activeZone = GM.zones[i];
                    break;
                }
            }
            
            if (activeZone != null)
            {
                //tracks the active zone and rotates to it 
                Vector2 direction = activeZone.transform.position - arrow.position;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                arrow.rotation = Quaternion.Euler(0, 0, angle);
            }
        }
    }
}
