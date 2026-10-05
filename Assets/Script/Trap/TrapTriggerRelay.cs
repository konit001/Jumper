using UnityEngine;

public class TrapTriggerRelay : MonoBehaviour
{
    public Trap parentTrap;

    void OnTriggerEnter2D(Collider2D other)
    {
        parentTrap.OnTriggerEnter2D(other);
    }
}