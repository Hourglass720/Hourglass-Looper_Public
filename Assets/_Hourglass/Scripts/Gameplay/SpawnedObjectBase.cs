using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.ObjectGripSystem;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay
{
    public class SpawnedObjectBase : MonoBehaviour
    {
        [SerializeField] protected GameObject smokePrefab;
        
        [SerializeField] private int pointValue;
        
        [SerializeField] public string objectName;
        [SerializeField] protected AudioClip spawnSe;
        [SerializeField] protected AudioClip destroySe;
        
        private Vector2Int _myGridPos;

        // 必要に応じて自分の座標を返すプロパティ
        public Vector2Int MyGridPos => _myGridPos;

        // セーブデータから復元して置いたオブジェクトなら true（Start の前に設定する）
        // true のとき、生成時の演出（煙とSE）を出さない。破壊時の煙（DestroySelf / ExecuteGridDestructionProcess）には影響しない
        public bool IsRestoredFromSave { get; set; }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected virtual void Start()
        {
            if (IsRestoredFromSave) return;

            if (smokePrefab != null)
            {
                Instantiate(smokePrefab,transform.position, Quaternion.identity);
            }

            if (spawnSe != null)
            {
                AudioManager.Instance.PlaySe(spawnSe);
            }
            else
            {
                AudioManager.Instance.PlayDefaultSpawnSe();
            }
        }
        
        public virtual void GetSpawnedObjectCount()
        {
            // 将来的にスポーン数を返す処理を書く
        }
        
        public virtual void GetDroppedObjectCount()
        {
            // 将来的にドロップ数を返す処理を書く
        }

        protected virtual void DestroySelf()
        { // ... 破壊処理 ...
            ScoreManager.Instance.TryChangeScoreCount(pointValue,objectName);
            AudioManager.Instance.PlaySe(destroySe);
            Destroy(gameObject);
        }

        public void ExecuteGridDestructionProcess()
        {
            if(smokePrefab != null) Instantiate(smokePrefab,transform.position, Quaternion.identity);
        }

        protected virtual void RemoveFromGrid()
        {
            ObjectGridManager.Instance.ClearGrid(_myGridPos.x, _myGridPos.y);
        }
        
        // スポナーから呼び出して、座標をセットしてもらう関数
        public void SetGridPosition(Vector2Int pos)
        {
            _myGridPos = pos;
            Debug.Log($"私は座標 {pos} に設置されました！");
        }
    }
}
