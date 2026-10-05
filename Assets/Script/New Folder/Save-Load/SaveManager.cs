using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;

    private string savePath;
    private GameData pendingData; // ข้อมูลที่รอ apply หลังโหลดฉากเสร็จ

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            string saveDir = Path.Combine(Application.persistentDataPath, "Saves");
            if (!Directory.Exists(saveDir))
                Directory.CreateDirectory(saveDir);

            savePath = Path.Combine(saveDir, "save.json");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ---------------- SAVE ----------------

    public void SaveGame()
    {
        GameData data = new GameData();
        data.currentScene = SceneManager.GetActiveScene().name;

        foreach (ISaveable saveable in FindAllSaveables())
        {
            saveable.Save(ref data);
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("บันทึกเกมแล้วที่: " + savePath);
    }

    // ---------------- LOAD ----------------

    public bool HasSaveFile()
    {
        return File.Exists(savePath);
    }

    // เรียกอันนี้ตอนกด "Continue" - จะโหลดฉากที่เซฟไว้ แล้วยัดข้อมูลกลับให้ ISaveable ทุกตัวอัตโนมัติ
    public void LoadGame()
    {
        if (!HasSaveFile())
        {
            Debug.LogWarning("ไม่พบไฟล์เซฟ");
            return;
        }

        string json = File.ReadAllText(savePath);
        pendingData = JsonUtility.FromJson<GameData>(json);

        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(pendingData.currentScene);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (pendingData == null) return;

        foreach (ISaveable saveable in FindAllSaveables())
        {
            saveable.Load(pendingData);
        }

        pendingData = null;
    }

    // ---------------- DELETE ----------------

    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("ลบไฟล์เซฟแล้ว");
        }
    }

    // ---------------- HELPERS ----------------

    // หา MonoBehaviour ทุกตัวในฉากปัจจุบันที่ implement ISaveable
    // (รวมถึงตัวที่ DontDestroyOnLoad อย่าง PlayerController ด้วย)
    private ISaveable[] FindAllSaveables()
    {
        return FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<ISaveable>()
            .ToArray();
    }
}