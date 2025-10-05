#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class PlaceholderSceneBuilder : EditorWindow
{
    [MenuItem("MaxLike/Generate Placeholder iOS Scenes (ThirdPerson Cinematic)")]
    static void GenerateScenes()
    {
        string[] scenes = new string[] {
            "WarehouseScene_iOS",
            "RooftopPursuitScene_iOS",
            "SubwayAmbushScene_iOS",
            "HotelRaidScene_iOS",
            "FinalLabScene_iOS"
        };

        string sceneFolder = "Assets/Scenes";
        if (!AssetDatabase.IsValidFolder(sceneFolder)) AssetDatabase.CreateFolder("Assets", "Scenes");

        // Create prefabs folder
        string prefabFolder = "Assets/Prefabs";
        if (!AssetDatabase.IsValidFolder(prefabFolder)) AssetDatabase.CreateFolder("Assets", "Prefabs");

        // Create Player prefab (Capsule)
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        var cc = player.AddComponent<CharacterController>();
        var controller = player.AddComponent(typeof(PlayerControllerThirdPerson)) as PlayerControllerThirdPerson;
        player.AddComponent<Rigidbody>().isKinematic = true;
        // fire point
        GameObject firePoint = new GameObject("FirePoint"); firePoint.transform.SetParent(player.transform); firePoint.transform.localPosition = new Vector3(0, 1.2f, 0.7f);
        controller.firePoint = firePoint.transform;
        // save prefab
        string playerPrefabPath = prefabFolder + "/Player.prefab";
        PrefabUtility.SaveAsPrefabAsset(player, playerPrefabPath);
        GameObject.DestroyImmediate(player);

        // Enemy prefab (Cube)
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        enemy.name = "Enemy";
        enemy.AddComponent<SimpleEnemyAI>();
        string enemyPrefabPath = prefabFolder + "/Enemy.prefab";
        PrefabUtility.SaveAsPrefabAsset(enemy, enemyPrefabPath);
        GameObject.DestroyImmediate(enemy);

        // Bullet prefab (Sphere)
        GameObject bullet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bullet.name = "Bullet";
        var rb = bullet.AddComponent<Rigidbody>();
        rb.useGravity = false;
        bullet.AddComponent<BasicBullet>();
        string bulletPrefabPath = prefabFolder + "/Bullet.prefab";
        PrefabUtility.SaveAsPrefabAsset(bullet, bulletPrefabPath);
        GameObject.DestroyImmediate(bullet);

        // Create Scenes with spawn points and camera
        foreach (var sname in scenes)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // ground plane
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(6,1,6);
            // lighting
            GameObject light = new GameObject("Directional Light"); var l = light.AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 1f;
            // Player instance
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(playerPrefabPath);
            var playerInst = PrefabUtility.InstantiatePrefab(playerPrefab) as GameObject;
            playerInst.transform.position = new Vector3(0, 1, 0);
            // Camera
            GameObject cam = new GameObject("Main Camera"); var camComp = cam.AddComponent<Camera>(); cam.tag = "MainCamera";
            var camCtrl = cam.AddComponent<ThirdPersonCamera>();
            camCtrl.target = playerInst.transform;
            camCtrl.offset = new Vector3(0, 1.6f, -3.5f);
            cam.transform.position = playerInst.transform.position + camCtrl.offset;
            cam.transform.LookAt(playerInst.transform.position + Vector3.up * 1.4f);
            // Spawn points
            GameObject spRoot = new GameObject("SpawnPoints");
            for (int i=0;i<4;i++)
            {
                GameObject sp = new GameObject("SpawnPoint_"+i);
                sp.transform.SetParent(spRoot.transform);
                sp.transform.position = new Vector3((i-1.5f)*3f, 0, 5f + i*2f);
            }
            // Add sample enemies
            var enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(enemyPrefabPath);
            for (int i=0;i<3;i++)
            {
                var e = PrefabUtility.InstantiatePrefab(enemyPrefab) as GameObject;
                e.transform.position = new Vector3((i-1)*2.5f, 0.5f, 6f + i);
                var se = e.GetComponent<SimpleEnemyAI>();
                if (se) { var pp = new GameObject("PatrolPoint"); pp.transform.position = e.transform.position + Vector3.forward*2f; se.patrolPoint = pp.transform; }
            }
            // Save scene
            string scenePath = sceneFolder + "/" + sname + ".unity";
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Done", "Generated placeholder scenes and prefabs under Assets/Scenes and Assets/Prefabs.", "OK");
    }
}
#endif
