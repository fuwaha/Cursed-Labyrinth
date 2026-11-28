using _8likeGame.Scripts.Stage;
using UnityEngine;
namespace _8likeGame.Scripts.Managers
{
    public class StageManager : MonoBehaviour
    {
        // [SerializeField] private StageGenerator _stageGenerator;
        // [SerializeField] private StageRenderer _stageRenderer;
        // ステージデータを管理する変数
        private StageData _stageData = null;
        public StageData GetStageData() => _stageData;
        public void SaveStageData(StageData data) => _stageData = data;
        public void ResetStageData() => _stageData = null;
    }
}
