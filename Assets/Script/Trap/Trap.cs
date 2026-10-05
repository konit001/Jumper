using UnityEngine;

public abstract class Trap : MonoBehaviour
{
    protected bool IsTrapStart;

    protected virtual void Start() { }
    protected virtual void Update() { }
    protected virtual void OnDrawGizmosSelected() { }

    public virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsTrapStart = true;
        }
    }

    public virtual void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsTrapStart = false; // ต้องมีบรรทัดนี้ FadeTrap ถึงจะทำงานได้
        }
    }

    public virtual void OnCollisionEnter2D(Collision2D other){ }
}