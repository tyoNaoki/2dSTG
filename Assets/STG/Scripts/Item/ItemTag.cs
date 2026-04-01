using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    public class ItemTag
    {
        private string m_Tag;

        public ItemTag(string tag)
        {
            m_Tag = tag;
        }

        public bool CanUnlock(string tag)
        {
            return m_Tag == tag;
        }
    }
}
