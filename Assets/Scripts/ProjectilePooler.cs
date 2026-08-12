using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public GameObject prefab;
    public int poolSize = 10;

    private List<GameObject> pool;

    private void Start()
    {
        InitializePool();
    }

    private void InitializePool()
    {
        pool = new List<GameObject>();

        for(int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab, Vector2.zero, Quaternion.identity);
            obj.SetActive(false);
            pool.Add(obj);
        }
    }

    public GameObject GetPooledObject()
    {
        foreach(GameObject obj in pool)
        {
            if(!obj.activeInHierarchy)
            {
                return obj;
            }
        }
        //no inactive object found -> create new obj and add it to pool
        return CreateNewObj();
    }

    private GameObject CreateNewObj()
    {
        GameObject obj = Instantiate(prefab, Vector2.zero, Quaternion.identity);
        obj.SetActive(false);
        pool.Add(obj);

        return obj;
    }
}
