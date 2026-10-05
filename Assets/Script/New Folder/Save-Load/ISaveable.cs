using UnityEngine;

public interface ISaveable
{
    void Save(ref GameData data);
    void Load(GameData data);
}
