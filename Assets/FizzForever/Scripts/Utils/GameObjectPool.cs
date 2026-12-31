using System;
using System.Collections.Generic;
using UnityEngine;

namespace FizzForever.Utils
{
    /// <summary>Small reusable pool so bullets and numbers do not spam the GC.</summary>
    public class GameObjectPool
    {
        private readonly Func<GameObject> _factory;
        private readonly Stack<GameObject> _idle = new Stack<GameObject>();
        private readonly Transform _parent;

        public GameObjectPool(Func<GameObject> factory, Transform parent, int prewarm = 0)
        {
            _factory = factory;
            _parent = parent;
            for (int i = 0; i < prewarm; i++)
            {
                GameObject go = _factory();
                go.SetActive(false);
                go.transform.SetParent(_parent, false);
                _idle.Push(go);
            }
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            GameObject go = _idle.Count > 0 ? _idle.Pop() : _factory();
            go.transform.SetPositionAndRotation(position, rotation);
            go.SetActive(true);
            return go;
        }

        public void Release(GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            go.transform.SetParent(_parent, false);
            _idle.Push(go);
        }

        public void Clear()
        {
            _idle.Clear();
        }
    }
}
