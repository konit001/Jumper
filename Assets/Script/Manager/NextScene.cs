using UnityEngine;

public class NextScene : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && LevelCompleteUiManager.instance != null)
        {
            LevelCompleteUiManager.instance.Panel.SetActive(true);
        }       
    }
}