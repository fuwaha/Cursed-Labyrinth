using System.Collections.Generic;
using System.Threading.Tasks;
using _8likeGame.Scripts.Stage;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    // [SerializeField] private StageGenerator stageGenerator;
    // [SerializeField] private StageRenderer stageRenderer;
    // ステージデータを管理する変数
    private StageData stageData = null;
    public StageData GetStageData() => stageData;
    public void SaveStageData(StageData data) => stageData = data;
    public void ResetStageData() => stageData = null;
}
