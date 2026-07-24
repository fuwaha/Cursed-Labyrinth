using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Entity
{
    public class MovePointPool
    {
        public List<MovePoint> movePoints = new List<MovePoint>();
        private MovePoint _currentMovePoint;

        public void AddMovePoint(MovePoint movePoint)
        {
            if (!movePoints.Contains(movePoint))
            {
                movePoints.Add(movePoint);
            }
        }

        public void RemoveMovePoint(MovePoint movePoint)
        {
            if (movePoints.Contains(movePoint))
            {
                movePoints.Remove(movePoint);
            }
        }

        public void ClearMovePoints()
        {
            movePoints.Clear();
        }

        public MovePoint GetNextMovePoint()
        {
            MovePoint nextMovePoint;

            if (movePoints.Count == 0)
            {
                Debug.Log("行先ポイントがありません");
                return null;
            }

            nextMovePoint = movePoints[Random.Range(0, movePoints.Count)];

            return nextMovePoint;
        }
    }
}
