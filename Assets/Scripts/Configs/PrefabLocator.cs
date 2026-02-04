using System.Collections.Generic;
using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "PrefabLocator", menuName = "Configs/Prefab Locator", order = 2)]
    public class PrefabLocator : ScriptableObject
    {
        [System.Serializable]
        private struct PrefabEntry
        {
            public string Id;
            public GameObject Prefab;
        }

        [Header("Prefabs")]
        [SerializeField] private List<PrefabEntry> _entries;

        private Dictionary<string, GameObject> _prefabCache;

        public void InitializeCache()
        {
            _prefabCache = new Dictionary<string, GameObject>();
            foreach (var prefabEntry in _entries)
            {
                _prefabCache.Add(prefabEntry.Id, prefabEntry.Prefab);
            }
        }

        public GameObject GetPrefabById(string id)
        {
            return _prefabCache[id];
        }
    }
}