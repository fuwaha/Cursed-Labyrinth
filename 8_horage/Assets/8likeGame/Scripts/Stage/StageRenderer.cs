using System.Collections.Generic;
using UnityEngine;
using _8likeGame.Scripts.Entity;
using _8likeGame.Scripts.Managers;

namespace _8likeGame.Scripts.Stage
{
    public class StageRenderer : MonoBehaviour
    {
        [SerializeField] private GameObject _tilePrefab;
        [SerializeField] private GameObject _ofudaPrefab;
        [SerializeField] private GameObject _startPointPrefab;
        [SerializeField] private GameObject _stagePrefab;
        [SerializeField] private GameObject _entityPrefab;
        private GameObject _stage = null;
        private GameObject _entity = null;
        private Transform _startPoint;
        private StageData _stageData;
        // エンティティの配置ポイントを保持するリスト
        public List<Transform> SetEntityPoints { get; private set; } = new List<Transform>();

        void Start()
        {
            SetUpStage();
            if (_stageData == null)
            {
                _stageData = GameManager.Instance.StageManager.GetStageData();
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
            _stage = Instantiate(_stagePrefab, transform);
            _startPoint = Instantiate(_startPointPrefab, _stage.transform).
            GetComponent<StartPoint>().ConnectPoint;

            _entity = Instantiate(_entityPrefab, _stage.transform);
        }

        private void SetUpEntity()
        {
            if (_entity != null)
                _entity.GetComponent<SettingEntity>().Setting(this);
            _entity = null;
        }

        private List<string> GetWallDirection(int x, int y)
        {
            var directions = new List<string>();
            if (_stageData.Get(x, y + 1) == StageData.TYPE_ROAD || _stageData.Get(x, y + 1) == StageData.TYPE_OFUDAROAD)
                directions.Add("Up");
            if (_stageData.Get(x, y - 1) == StageData.TYPE_ROAD || _stageData.Get(x, y - 1) == StageData.TYPE_OFUDAROAD)
                directions.Add("Down");
            if (_stageData.Get(x + 1, y) == StageData.TYPE_ROAD || _stageData.Get(x + 1, y) == StageData.TYPE_OFUDAROAD)
                directions.Add("Right");
            if (_stageData.Get(x - 1, y) == StageData.TYPE_ROAD || _stageData.Get(x - 1, y) == StageData.TYPE_OFUDAROAD)
                directions.Add("Left");
            return directions;
        }

        public void Generate()
        {
            _stageData = GameManager.Instance.StageManager.GetStageData();

            Transform previousRightPoint = null;
            Road road;
            for (int x = 0; x < _stageData.Width; x++)
            {
                Transform previousEndPoint = null;
                for (int y = 0; y < _stageData.Height; y++)
                {
                    int tileType = _stageData.Get(x, y); // タイルの種類を取得
                    GameObject block = Instantiate(_tilePrefab, _stage.transform);

                    road = block.GetComponent<Road>();

                    if (x == 0 && y == 0)
                    {
                        previousEndPoint = _startPoint;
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
                        road.SetOfuda(_ofudaPrefab);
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
            if (_stage != null)
                Destroy(_stage);
            _stage = null;
        }

    }
}
