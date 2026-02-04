using System.Collections.Generic;
using UnityEngine;

namespace Pools
{
    public class ObjectPool<T> where T : MonoBehaviour
    {
        private readonly GameObject _prefab;
        private readonly int _initialSize;
        private readonly List<T> _pooledObjects;
        private readonly Dictionary<int, T> _activeObjects;

        public ObjectPool(GameObject prefab, int initialSize = 10)
        {
            _prefab = prefab;
            _initialSize = initialSize;
            _pooledObjects = new List<T>();
            _activeObjects = new Dictionary<int, T>();

            InitializePool();
        }

        private void InitializePool()
        {
            for (int i = 0; i < _initialSize; i++)
            {
                CreatePooledObject();
            }
        }

        private void CreatePooledObject()
        {
            GameObject instance = Object.Instantiate(_prefab);
            instance.SetActive(false);
            T component = instance.GetComponent<T>();
            _pooledObjects.Add(component);
        }

        public T GetObject(int entity)
        {
            T obj;

            if (_pooledObjects.Count > 0)
            {
                int lastIndex = _pooledObjects.Count - 1;
                obj = _pooledObjects[lastIndex];
                _pooledObjects.RemoveAt(lastIndex);
            }
            else
            {
                CreatePooledObject();
                int lastIndex = _pooledObjects.Count - 1;
                obj = _pooledObjects[lastIndex];
                _pooledObjects.RemoveAt(lastIndex);
            }

            obj.gameObject.SetActive(true);
            _activeObjects.Add(entity, obj);
            return obj;
        }

        public void ReturnObject(int entity)
        {
            if (_activeObjects.TryGetValue(entity, out T obj))
            {
                obj.gameObject.SetActive(false);
                _activeObjects.Remove(entity);
                _pooledObjects.Add(obj);
            }
        }

        public bool TryGetObjectByEntity(int entity, out T result)
        {
            return _activeObjects.TryGetValue(entity, out result);
        }
    }
}
