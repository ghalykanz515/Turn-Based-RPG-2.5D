using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using RPGTest.Architecture;

namespace RPGTest.Core.Managers
{
    public class ObjectPoolManager : MonoBehaviour
    {
        private readonly Dictionary<GameObject, IObjectPool<GameObject>> poolDictionary = new Dictionary<GameObject, IObjectPool<GameObject>>();

        private Transform poolContainerParent;

        private void Awake()
        {
            if (!ServiceLocator.Current.Register<ObjectPoolManager>(this))
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);

            GameObject containerObj = new GameObject("[ObjectPoolContainer]");
            poolContainerParent = containerObj.transform;
            DontDestroyOnLoad(containerObj);
        }

        private void OnDestroy()
        {
            ServiceLocator.Current.Unregister<ObjectPoolManager>(this);
        }

        public GameObject GetObject(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return null;

            if (!poolDictionary.ContainsKey(prefab))
            {
                CreatePoolForPrefab(prefab);
            }

            GameObject spawnedObj = poolDictionary[prefab].Get();
            
            spawnedObj.transform.position = position;
            spawnedObj.transform.rotation = rotation;

            return spawnedObj;
        }

        private void CreatePoolForPrefab(GameObject prefab)
        {
            IObjectPool<GameObject> newPool = new ObjectPool<GameObject>(
                createFunc: () => CreateNewInstance(prefab),
                actionOnGet: (obj) => obj.SetActive(true),
                actionOnRelease: (obj) => 
                {
                    obj.SetActive(false);
                    if (obj != null) obj.transform.SetParent(poolContainerParent, false); 
                },
                actionOnDestroy: (obj) => Destroy(obj),
                collectionCheck: true,
                defaultCapacity: 10,
                maxSize: 50
            );

            poolDictionary.Add(prefab, newPool);
        }

        private GameObject CreateNewInstance(GameObject prefab)
        {
            GameObject instance = Instantiate(prefab, poolContainerParent);
            
            ObjectPooling pooledScript = instance.GetComponent<ObjectPooling>();
            if (pooledScript == null)
            {
                pooledScript = instance.AddComponent<ObjectPooling>();
            }

            pooledScript.Initialize((objToReturn) => 
            {
                if (poolDictionary.TryGetValue(prefab, out var pool))
                {
                    pool.Release(objToReturn);
                }
                else
                {
                    Destroy(objToReturn);
                }
            });

            return instance;
        }
    }
}