using System.Collections.Generic;
using Cysharp.Threading.Tasks;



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
            // ステージの幅と高さを設定
            stageData.InitializeMap(stageWidth, stageHeight, StageData.TYPE_WALL); 

            // スタート位置から掘り始める
            Dig(stageData, StartPosX, StartPosY);
            SelectSetOfudaRoad(stageData);

            Roads.Clear();
            GameManager.Instance._stageManager.SaveStageData(stageData);
            return UniTask.CompletedTask;
        }

        //縦横方向のブロックを調べ、2ブロック先が壁の場合、間のブロックを道にする(穴掘り法)
        private void Dig(StageData stageData, int x, int y)
        {
            Vector2 Pos = new Vector2(x, y);
            stageData.Set(x, y, StageData.TYPE_ROAD);
            Roads.Add(Pos);

            //インデックスをシャッフル
            System.Shuffle.shuffle(dirList);

            foreach (Vector2 dir in dirList)
            {
                Vector2 nextPos = Pos + dir * 2;

                int nextBlockData = stageData.Get((int)nextPos.x, (int)nextPos.y);

                //2ブロック先が道で、間のブロックが壁の場合、20%の確率で間のブロックを道にする
                if (nextBlockData == StageData.TYPE_ROAD &&
                stageData.Get((int)(Pos.x + dir.x), (int)(Pos.y + dir.y)) == StageData.TYPE_WALL &&
                Random.Range(0, 100) <= 20)
                {
                    stageData.Set((int)(Pos.x + dir.x), (int)(Pos.y + dir.y), StageData.TYPE_ROAD);
                }

                //2ブロック先が壁の場合、間のブロックを道にする、道にしたら次を掘る
                if (nextBlockData == StageData.TYPE_WALL)
                {
                    Vector2 vector2 = new Vector2(Pos.x + dir.x, Pos.y + dir.y);
                    stageData.Set((int)(Pos.x + dir.x), (int)(Pos.y + dir.y), StageData.TYPE_ROAD);
                    Roads.Add(vector2);
                    Dig(stageData, (int)nextPos.x, (int)nextPos.y);
                }
            }
        }

        //生成し終わったのちに、道の中からランダムにお札を置く場所を選ぶ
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
