using System.Collections.Generic;
using _8likeGame.Scripts.Stage;
using UnityEngine;

namespace _8likeGame.Scripts.Entity
{
    public class SettingEntity : MonoBehaviour
    {
        private List<Transform> SetPoints = new List<Transform>();
        [Tooltip("エンティティの生成数指定")]
        //この先エンティティを増やすことがあれば処理を変える
        [SerializeField] private int InstantiateEntityCount;
        [SerializeField] private GameObject KaoPrefab;
        public void Setting(StageRenderer stageRenderer)
        {
            SetPoints = stageRenderer.SetEntityPoints;

            if (SetPoints.Count == 0) return;
            for (int i = 0; i < InstantiateEntityCount; i++)
            {
                int index = Random.Range(0, SetPoints.Count);
                GameObject Entity = Instantiate(KaoPrefab, transform);

                var Kao = Entity.GetComponent<Kao>();
                Kao.PleaseSettingEntity(this);

                Entity.transform.position = SetPoints[index].position;
            }
        }

        public Transform GetNextMovePoint()
        {
            if (SetPoints.Count == 0) return null;
            int index = Random.Range(0, SetPoints.Count);
            return SetPoints[index];
        }
    }
}
