using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // ต้องเพิ่มบรรทัดนี้เพื่อใช้งานการเปลี่ยน Scene

public class LevelCompleteUiManager : MonoBehaviour
{
    public static LevelCompleteUiManager instance;

    [Header("UI")]
    public GameObject Panel;
    public Button Next;
    public Button ReStart;
    public Button Back;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (Next != null)
        {
            Next.onClick.AddListener(OnNextButton);
        }

        if (ReStart != null)
        {
            ReStart.onClick.AddListener(OnReStartButton);
        }

        if (Back != null)
        {
            Back.onClick.AddListener(OnBackButton);
        }
    }

    public void OnNextButton()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex);
        Panel.SetActive(false);
    }

    public void OnReStartButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Panel.SetActive(false);
    }

    public void OnBackButton()
    {
        // SceneManager.LoadScene("MainMenu");
        // Panal.SetActive(false);
    }
}