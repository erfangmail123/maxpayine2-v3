using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "MaxLike/LevelData", order = 0)]
public class LevelData : ScriptableObject
{
    public string levelID;
    [TextArea] public string title;
    [TextArea] public string description;
    public string sceneName; // store scene name for SceneManager.LoadScene
    public AudioClip music;
    public float timeLimit = 0f; // 0 means no limit
    public SpawnWave[] waves;
    public Vector3 playerStartPosition;
    public bool enableBulletTime = true;
    public float recommendedDifficulty = 1f;
}

[System.Serializable]
public class SpawnWave
{
    public string waveName;
    public float delayBeforeWave = 0f;
    public SpawnGroup[] groups;
}

[System.Serializable]
public class SpawnGroup
{
    public GameObject enemyPrefab;
    public int count = 1;
    public float spawnRate = 1f; // per second
    public Transform[] spawnPoints;
}
