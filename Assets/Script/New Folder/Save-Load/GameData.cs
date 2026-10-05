using UnityEngine;

[System.Serializable]
public class GameData
{
    public int coinCount;
    public int starCount;
    public int totalStarsInLevel;

    public string currentScene;

    public float playerPosX;
    public float playerPosY;

    public bool hasPlayerPosition; // กันกรณีที่ยังไม่เคยเซฟตำแหน่งผู้เล่น
}
