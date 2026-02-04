using System.Collections.Generic;
using UnityEngine;

namespace Pools
{
    public class PoolSet
    {
        private readonly Dictionary<string, IPool> _pools = new();

        public void RegisterPool(string name, IPool pool)
        {
            _pools[name] = pool;
        }
        
        public bool TryGetPool<T>(string name, out ObjectPool<T> pool) where T : MonoBehaviour
        {
            if (!_pools.TryGetValue(name, out IPool poolInstance))
            {
                pool = null;
                return false;
            }

            if (poolInstance is ObjectPool<T> objectPool)
            {
                pool = objectPool;
                return true;
            }
            pool = null;
            return false;
        }
    }
}