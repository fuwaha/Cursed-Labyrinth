using System.Collections.Generic;
using UnityEngine;
using _8likeGame.Scripts.Entity;

namespace _8likeGame.Scripts.Stage
{
    public class StageRenderer : MonoBehaviour
    {
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private GameObject ofudaPrefab;
        [SerializeField] private GameObject StartPointPrefab;
        [SerializeField] private GameObject StagePrefab;
        [SerializeField] private GameObject EntityPrefab;
        private GameObject stage = null;
        private GameObject entity = null;
        private Transform StartPoint;
        private StageData stageData;
        // エンティティの配置ポイントを保持するリスト
        public List<Transform> SetEntityPoints { get; private set; } = new List<Transform>();

        void Start()
        {
            SetUpStage();
            if (stageData == null)
            {
                stageData = GameManager.Instance._stageManager.GetStageData();
                Generate();
                SetUpEntity();
                Debug.Log("生成完了");
            }
            else
            {
                Debug.LogError("生成失敗");
            }
        }

        private void SetUpStage()
        {
            stage = Instantiate(StagePrefab, transform);
            StartPoint = Instantiate(StartPointPrefab, stage.transform).
            GetComponent<StartPoint>().ConnectPoint;

            entity = Instantiate(EntityPrefab, stage.transform);
        }

        private void SetUpEntity()
        {
            if (entity != null)
                entity.GetComponent<SettingEntity>().Setting(this);
            entity = null;
        }

        private List<string> GetWallDirection(int x, int y)
        {
            var directions = new List<string>();
            if (stageData.Get(x, y + 1) == StageData.TYPE_ROAD || stageData.Get(x, y + 1) == StageData.TYPE_OFUDAROAD)
                directions.Add("Up");
            if (stageData.Get(x, y - 1) == StageData.TYPE_ROAD || stageData.Get(x, y - 1) == StageData.TYPE_OFUDAROAD)
                directions.Add("Down");
            if (stageData.Get(x + 1, y) == StageData.TYPE_ROAD || stageData.Get(x + 1, y) == StageData.TYPE_OFUDAROAD)
                directions.Add("Right");
            if (stageData.Get(x - 1, y) == StageData.TYPE_ROAD || stageData.Get(x - 1, y) == StageData.TYPE_OFUDAROAD)
                directions.Add("Left");
            return directions;
        }

        public void Generate()
        {
            stageData = GameManager.Instance._stageManager.GetStageData();

            Transform previousRightPoint = null;
            Road road;
            for (int x = 0; x < stageData._width; x++)
            {
                Transform previousEndPoint = null;
                for (int y = 0; y < stageData._height; y++)
                {
                    int tileType = stageData.Get(x, y); // タイルの種類を取得
                    GameObject block = Instantiate(tilePrefab, stage.transform);

                    road = block.GetComponent<Road>();

                    if (x == 0 && y == 0)
                    {
                        previousEndPoint = StartPoint;
                        road.CreateWall(block, "Down");
                    }

                    //ブロック同士の接続ポイント
                    Transform startPoint = road.DownPoint.transform;
                    Transform endPoint = road.UpPoint.transform;

                    // タイルの種類に応じて処理を分岐
                    if (tileType == StageData.TYPE_ROAD || tileType == StageData.TYPE_OFUDAROAD)
                    {
                        var wallDirection = GetWallDirection(x, y);
                        foreach (var direction in wallDirection)
                        {
                            road.CreateWall(block, direction);
                        }
                    }
                    else if (tileType == StageData.TYPE_WALL)
                    {
                        // 壁タイルの場合は非表示にする
                        block.SetActive(false);
                    }

                    if (tileType == StageData.TYPE_OFUDAROAD)
                    {
                        road.SetOfuda(ofudaPrefab);
                    }

                    //ブロック同士の接続
                    if (previousEndPoint != null)
                    {
                        Vector3 offset = previousEndPoint.position - startPoint.position;
                        block.transform.position += offset;
                    }
                    else if (previousRightPoint != null)
                    {
                        Vector3 offset = previousRightPoint.position - road.LeftPoint.transform.position;
                        block.transform.position += offset;
                    }
                    if (y == 0)
                        previousRightPoint = road.RightPoint.transform;

                    previousEndPoint = endPoint;

                    // エンティティの配置ポイントを追加
                    if (tileType == StageData.TYPE_ROAD)
                    {
                        SetEntityPoints.Add(road.EntityPos);
                    }
                }
            }
        }

        public void ClearStage()
        {
            if (stage != null)
                Destroy(stage);
            stage = null;
        }

    }
}
