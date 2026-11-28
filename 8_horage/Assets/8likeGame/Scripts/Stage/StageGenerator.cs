using System.Collections.Generic;
using Cysharp.Threading.Tasks;



//using System.Numerics;
using UnityEngine;
using _8likeGame.Scripts.Common;
using _8likeGame.Scripts.Managers;
namespace _8likeGame.Scripts.Stage
{
    public class StageGenerator : MonoBehaviour
    {
        [SerializeField] private int _maxSetOfudaCount;
        [SerializeField] private int _stageWidth;
        [SerializeField] private int _stageHeight;

        private List<Vector2> _roads = new List<Vector2>();
        private int _startPosX = 0;
        private int _startPosY = 0;

        private async UniTaskVoid Start()
        {
            await GenerateStages();
            GameManager.Instance.StageGenerateCompleted();
        }

        private Vector2[] _dirList = new Vector2[]
        {
            Vector2.up,
            Vector2.down,
            Vector2.left,
            Vector2.right,
        };

        private UniTask GenerateStages()
        {
            StageData stageData = new StageData();
            // ステージの幅と高さを設定
            stageData.InitializeMap(_stageWidth, _stageHeight, StageData.TYPE_WALL);

            // スタート位置から掘り始める
            Dig(stageData, _startPosX, _startPosY);
            SelectSetOfudaRoad(stageData);

            _roads.Clear();
            GameManager.Instance.StageManager.SaveStageData(stageData);
            return UniTask.CompletedTask;
        }

        //縦横方向のブロックを調べ、2ブロック先が壁の場合、間のブロックを道にする(穴掘り法)
        private void Dig(StageData stageData, int x, int y)
        {
            Vector2 pos = new Vector2(x, y);
            stageData.Set(x, y, StageData.TYPE_ROAD);
            _roads.Add(pos);

            //インデックスをシャッフル
            ArrayShuffler.Shuffle(_dirList);

            foreach (Vector2 dir in _dirList)
            {
                Vector2 nextPos = pos + dir * 2;

                int nextBlockData = stageData.Get((int)nextPos.x, (int)nextPos.y);

                //2ブロック先が道で、間のブロックが壁の場合、20%の確率で間のブロックを道にする
                if (nextBlockData == StageData.TYPE_ROAD &&
                stageData.Get((int)(pos.x + dir.x), (int)(pos.y + dir.y)) == StageData.TYPE_WALL &&
                Random.Range(0, 100) <= 20)
                {
                    stageData.Set((int)(pos.x + dir.x), (int)(pos.y + dir.y), StageData.TYPE_ROAD);
                }

                //2ブロック先が壁の場合、間のブロックを道にする、道にしたら次を掘る
                if (nextBlockData == StageData.TYPE_WALL)
                {
                    Vector2 vector2 = new Vector2(pos.x + dir.x, pos.y + dir.y);
                    stageData.Set((int)(pos.x + dir.x), (int)(pos.y + dir.y), StageData.TYPE_ROAD);
                    _roads.Add(vector2);
                    Dig(stageData, (int)nextPos.x, (int)nextPos.y);
                }
            }
        }

        //生成し終わったのちに、道の中からランダムにお札を置く場所を選ぶ
        private void SelectSetOfudaRoad(StageData stageData)
        {
            for (int i = 0; i < _maxSetOfudaCount; i++)
            {
                int rand = Random.Range(0, _roads.Count);
                stageData.Set((int)_roads[rand].x, (int)_roads[rand].y, StageData.TYPE_OFUDAROAD);
                _roads.RemoveAt(rand);
            }
        }
    }
}
