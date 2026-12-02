using UnityEngine;
using System.Collections.Generic;

public class NextScene : MonoBehaviour
{
    public static NextScene instance;
    public List<GameObject> Apple = new List<GameObject>();
    public int AppleCount = 0;
    public int MaxAppleCount;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        Apple.AddRange(GameObject.FindGameObjectsWithTag("Item"));
        MaxAppleCount = Apple.Count;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (AppleCount >= MaxAppleCount)
        {
            if (other.CompareTag("Player") && LevelCompleteUiManager.instance != null)
            {
                LevelCompleteUiManager.instance.Panel.SetActive(true);
            }
        }
    }
}
