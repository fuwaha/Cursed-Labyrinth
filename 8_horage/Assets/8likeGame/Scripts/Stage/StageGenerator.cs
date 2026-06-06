using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;



//using System.Numerics;
using UnityEngine;
namespace _8likeGame.Scripts.Stage
{
    public class StageGenerator : MonoBehaviour
    {
        [SerializeField] private int MaxSetOfudaCount;
        [SerializeField] private int stageWidth;
        [SerializeField] private int stageHeight;

        private List<Vector2> Roads = new List<Vector2>();
        private int StartPosX = 0;
        private int StartPosY = 0;

        private async UniTaskVoid Start()
        {
            await GenerateStages();
            GameManager.Instance.StageGenerateCompleted();
        }

        private Vector2[] dirList = new Vector2[]
        {
            Vector2.up,
            Vector2.down,
            Vector2.left,
            Vector2.right,
        };

        private UniTask GenerateStages()
        {
            StageData stageData = new StageData();
            stageData.InitializeMap(stageWidth, stageHeight, StageData.TYPE_WALL); // ステージの幅と高さを設定

            _Dig(stageData, StartPosX, StartPosY); // スタート位置から掘り始める
            SelectSetOfudaRoad(stageData);

            Roads.Clear();
            GameManager.Instance._stageManager.SaveStageData(stageData);
            return UniTask.CompletedTask;
        }

        private void _Dig(StageData stageData, int x, int y)
        {
            Vector2 Pos = new Vector2(x, y);
            stageData.Set(x, y, StageData.TYPE_ROAD);
            Roads.Add(Pos);

            int[] dirIndices = { 0, 1, 2, 3 };

            System.Shuffle.shuffle(dirIndices);

            foreach (int dirIndex in dirIndices)
            {
                Vector2 dir = dirList[dirIndex];
                Vector2 nextPos = Pos + dir * 2;

                int Data = stageData.Get((int)nextPos.x, (int)nextPos.y);

                if (Data == StageData.TYPE_ROAD &&
                stageData.Get((int)(Pos.x + dir.x), (int)(Pos.y + dir.y)) == StageData.TYPE_WALL &&
                Random.Range(0, 100) < 20)
                {
                    stageData.Set((int)(Pos.x + dir.x), (int)(Pos.y + dir.y), StageData.TYPE_ROAD);
                }

                if (Data == StageData.TYPE_WALL)
                {
                    Vector2 vector2 = new Vector2(Pos.x + dir.x, Pos.y + dir.y);
                    stageData.Set((int)(Pos.x + dir.x), (int)(Pos.y + dir.y), StageData.TYPE_ROAD);
                    Roads.Add(vector2);
                    _Dig(stageData, (int)nextPos.x, (int)nextPos.y);
                }
            }
        }

        private void SelectSetOfudaRoad(StageData stageData)
        {
            for (int i = 0; i < MaxSetOfudaCount; i++)
            {
                int rand = Random.Range(0, Roads.Count);
                stageData.Set((int)Roads[rand].x, (int)Roads[rand].y, StageData.TYPE_OFUDAROAD);
                Roads.RemoveAt(rand);
            }
        }
    }
}
