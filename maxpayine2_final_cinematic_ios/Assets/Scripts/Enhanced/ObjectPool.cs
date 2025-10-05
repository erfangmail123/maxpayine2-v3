
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance;
    void Awake() { Instance = this; }

    Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();

    public GameObject Spawn(GameObject prefab, Vector3 pos, Quaternion rot)
    {
        if (!pools.ContainsKey(prefab) || pools[prefab].Count == 0)
        {
            var go = Instantiate(prefab, pos, rot);
            return go;
        }
        var obj = pools[prefab].Dequeue();
        obj.transform.position = pos;
        obj.transform.rotation = rot;
        obj.SetActive(true);
        return obj;
    }

    public void Despawn(GameObject prefab, GameObject instance)
    {
        instance.SetActive(false);
        if (!pools.ContainsKey(prefab)) pools[prefab] = new Queue<GameObject>();
        pools[prefab].Enqueue(instance);
    }
}
