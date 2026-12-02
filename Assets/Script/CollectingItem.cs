using UnityEngine;

public class CollectingItem : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Item"))
        {
            if(NextScene.instance != null)
            {
                NextScene.instance.AppleCount++;
            }
            
            Destroy(other.gameObject);
        }
    }
}
