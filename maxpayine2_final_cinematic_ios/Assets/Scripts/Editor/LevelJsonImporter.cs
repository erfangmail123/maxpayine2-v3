
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class LevelJsonImporter : EditorWindow
{
    string jsonPath = "Assets/Data/levels.json";
    [MenuItem("MaxLike/Import Levels From JSON")]
    static void Init() { GetWindow<LevelJsonImporter>("Import Levels"); }
    void OnGUI()
    {
        GUILayout.Label("Import LevelData ScriptableObjects from levels.json", EditorStyles.boldLabel);
        jsonPath = EditorGUILayout.TextField("JSON Path", jsonPath);
        if (GUILayout.Button("Import"))
        {
            if (!File.Exists(jsonPath)) { Debug.LogError("JSON not found: " + jsonPath); return; }
            string raw = File.ReadAllText(jsonPath);
            var wrapper = JsonUtility.FromJson<LevelJsonWrapper>(raw);
            if (wrapper == null || wrapper.levels == null) { Debug.LogError("Invalid JSON format"); return; }
            string folder = "Assets/Levels";
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets", "Levels");
            foreach (var L in wrapper.levels)
            {
                var asset = ScriptableObject.CreateInstance<LevelDataAsset>();
                asset.levelID = L.levelID;
                asset.title = L.title;
                asset.description = L.description;
                asset.sceneName = L.sceneName;
                asset.enableBulletTime = L.enableBulletTime;
                asset.playerStartPosition = new Vector3(L.playerStart.x, L.playerStart.y, L.playerStart.z);
                AssetDatabase.CreateAsset(asset, folder + "/" + asset.levelID + ".asset");
            }
            AssetDatabase.SaveAssets();
            Debug.Log("Imported " + wrapper.levels.Length + " levels.");
        }
    }
}

[System.Serializable]
public class LevelJsonWrapper { public LevelJsonEntry[] levels; }
[System.Serializable]
public class LevelJsonEntry { public string levelID; public string title; public string description; public string sceneName; public bool enableBulletTime; public Pos playerStart; }
[System.Serializable]
public class Pos { public float x; public float y; public float z; }

#endif
