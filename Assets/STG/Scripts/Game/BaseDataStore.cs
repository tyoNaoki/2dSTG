using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace App.BaseSystem.DataStores.ScriptableObjects
{
    /// <summary>
    /// データベースを外部から参照できるようにする
    /// </summary>
    public abstract class BaseDataStore<T, U> : MonoBehaviour where T : BaseDataBase<U> where U : BaseData
    {
        public T DataBase => dataBase;
        [SerializeField]
        protected T dataBase; // エディターでデータベースを指定

        /// <summary>
        /// 文字列を用いてデータベース内のデータを取得
        /// </summary>
        public U FindWithName(string name)
        {
            if (string.IsNullOrEmpty(name)) { return default; } // null回避

            return dataBase.ItemList.Find(e => e.Name == name);
        }

        /// <summary>
        /// idを用いてデータベース内のデータを取得
        /// </summary>
        public U FindWithId(string id)
        {
            return dataBase.ItemList.Find(e => e.Id == id);
        }

        /// <summary>
        /// prefab,name,idに一致するキャラを検索
        /// </summary>
        public U FindStatus(string name, string id)
        {
            // データリストをフィルターするためのクエリを作成
            var filteredItems = dataBase.ItemList.AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                filteredItems = filteredItems.Where(data => data.Name == name);
            }

            if (!string.IsNullOrEmpty(id))
            {
                filteredItems = filteredItems.Where(data => data.Id == id);
            }

            // 条件に一致する最初のアイテムを返す
            return filteredItems.FirstOrDefault();
        }
    }
}
