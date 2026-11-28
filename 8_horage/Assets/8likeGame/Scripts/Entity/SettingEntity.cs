using System.Collections.Generic;
using _8likeGame.Scripts.Stage;
using UnityEngine;

namespace _8likeGame.Scripts.Entity
{
    public class SettingEntity : MonoBehaviour
    {
        private List<Transform> _setPoints = new List<Transform>();
        [Tooltip("エンティティの生成数指定")]
        //この先エンティティを増やすことがあれば処理を変える
        [SerializeField] private int _instantiateEntityCount;
        [SerializeField] private GameObject _kaoPrefab;
        public void Setting(StageRenderer stageRenderer)
        {
            _setPoints = stageRenderer.SetEntityPoints;

            if (_setPoints.Count == 0) return;
            for (int i = 0; i < _instantiateEntityCount; i++)
            {
                int index = Random.Range(0, _setPoints.Count);
                GameObject entity = Instantiate(_kaoPrefab, transform);

                var kao = entity.GetComponent<Kao>();
                kao.PleaseSettingEntity(this);

                entity.transform.position = _setPoints[index].position;
            }
        }

        public Transform GetNextMovePoint()
        {
            if (_setPoints.Count == 0) return null;
            int index = Random.Range(0, _setPoints.Count);
            return _setPoints[index];
        }
    }
}
