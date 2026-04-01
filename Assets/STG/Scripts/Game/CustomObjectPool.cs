using System.Collections.Generic;
using UnityEngine;

namespace Unity.STG.Game
{
    public class CustomObjectPool<T>
    {
        private System.Func<T> createFunc;
        private System.Action<T> getAction;
        private System.Action<T> releaseAction;
        private System.Action<T> destroyAction;

        private int m_ActiveCount = 0;
        private Queue<T> m_Pool = new Queue<T>();
        
        public CustomObjectPool(System.Func<T> createFunc, System.Action<T> getAction, System.Action<T> releaseAction, System.Action<T> destroyAction)
        {
            this.createFunc = createFunc;
            this.getAction = getAction;
            this.releaseAction = releaseAction;
            this.destroyAction = destroyAction;
        }
        
        /// <summary> éwíËÇµÇΩêîçÏê¨
        /// <param name="çÏê¨êî"></param>
        public void Create(int createNum)
        {
            for (int i = 0; i < createNum; i++)
            {
                T obj = createFunc();
                m_Pool.Enqueue(obj);
            }
        }
        
        /// <summary> àÍëÃÇæÇØçÏê¨
        public void Create()
        {
            T obj = createFunc();
            m_Pool.Enqueue(obj);
        }
        
        public T Get()
        {
            m_ActiveCount++;
            if (m_Pool.Count > 0)
            {
                T obj = m_Pool.Dequeue();
                getAction?.Invoke(obj);
                return obj;
            }
            else
            {
                T obj = createFunc();
                getAction?.Invoke(obj);
                return obj;
            }
        }
        
        public void Release(T obj)
        {
            m_ActiveCount--;
            releaseAction?.Invoke(obj);
            m_Pool.Enqueue(obj);
        }
        
        public void Destroy(T obj)
        {
            destroyAction?.Invoke(obj);
        }

        public void ClearPool()
        {
            while (m_Pool.Count > 0)
            {
                T obj = m_Pool.Dequeue();
                destroyAction?.Invoke(obj);
            }

            m_Pool.Clear();
        }

        public int Count()
        {
            return m_Pool.Count;
        }

        public int ActiveCount()
        {
            return m_ActiveCount;
        }
    }
}
