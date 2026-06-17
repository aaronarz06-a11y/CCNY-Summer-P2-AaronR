using UnityEngine;

public class Statemachineprac : MonoBehaviour
{
    public PlayerState State = PlayerState.Idle; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

public void SetState(PlayerState s)
{
    State = s;
    if (State == PlayerState.Idle)
    {
        
    }
}
}
