using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public LevelData currentLevel;
    public List<LevelData> allLevels;

    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    public void StartLevel(LevelData level)
    {
        currentLevel = level;
        StartCoroutine(LoadLevelCoroutine(level));
    }

    private IEnumerator LoadLevelCoroutine(LevelData level)
    {
        if (!string.IsNullOrEmpty(level.sceneName)) {
            AsyncOperation op = SceneManager.LoadSceneAsync(level.sceneName);
            while(!op.isDone) yield return null;
        }
        yield return null; // allow scene to initialize
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) player.transform.position = level.playerStartPosition;

        if (level.music != null) {
            var audio = FindObjectOfType<AudioSource>();
            if (audio) { audio.clip = level.music; audio.loop = true; audio.Play(); }
        }

        StartCoroutine(RunWaves(level));
    }

    private IEnumerator RunWaves(LevelData level)
    {
        if (level.waves == null) yield break;
        foreach (var wave in level.waves)
        {
            yield return new WaitForSeconds(wave.delayBeforeWave);
            foreach (var group in wave.groups)
            {
                StartCoroutine(SpawnGroupCoroutine(group));
            }
        }
    }

    private IEnumerator SpawnGroupCoroutine(SpawnGroup group)
    {
        if (group.spawnPoints == null || group.spawnPoints.Length == 0) yield break;
        for (int i=0;i<group.count;i++)
        {
            int pointIndex = Random.Range(0, group.spawnPoints.Length);
            Transform sp = group.spawnPoints[pointIndex];
            Instantiate(group.enemyPrefab, sp.position, sp.rotation);
            yield return new WaitForSeconds(1f / Mathf.Max(0.0001f, group.spawnRate));
        }
    }
}
