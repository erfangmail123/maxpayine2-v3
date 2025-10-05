
using UnityEngine;
[CreateAssetMenu(fileName = "LevelDataAsset", menuName = "MaxLike/LevelDataAsset", order = 1)]
public class LevelDataAsset : ScriptableObject
{
    public string levelID;
    [TextArea] public string title;
    [TextArea] public string description;
    public string sceneName;
    public bool enableBulletTime = true;
    public Vector3 playerStartPosition;
}
