using UnityEngine;

namespace App.BaseSystem.DataStores.ScriptableObjects
{
    /// <summary>
    /// ScriptableObject‚ÅŠÇ—‚³‚ê‚éƒf[ƒ^‚ÌŠî”Õ
    /// </summary>
    public abstract class BaseData : ScriptableObject
    {
        [SerializeField]
        private new string name;
        public string Name => name;

        [SerializeField]
        private string id;
        public string Id => id;
    }
}
