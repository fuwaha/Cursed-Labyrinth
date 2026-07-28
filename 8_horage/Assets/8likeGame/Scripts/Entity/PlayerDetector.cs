using System;
using UnityEngine;
using UnityEngine.AI;
using _8likeGame.Scripts.Player;

namespace _8likeGame.Scripts.Entity
{
    public class PlayerDetector : MonoBehaviour
    {
        [SerializeField] private float viewDistance;
        [SerializeField] private float viewAngle;
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private LayerMask obstacleLayer;
        private Transform player;
        public static event Action PlayerInSight;
        public static event Action PlayerOutOfSight;
        private bool PlayerInSighting = false;

        void OnEnable()
        {
            PlayerStatus.ReturnPlayerTransform += SetplayerTransform;
        }

        void OnDisable()
        {
            PlayerStatus.ReturnPlayerTransform -= SetplayerTransform;
        }

        private void SetplayerTransform(Transform PlayerTransform)
        {
            player = PlayerTransform;
        }

        public bool isPlayerInSight(Transform EntityTransform, out float dist)
        {
            Collider[] targets = Physics.OverlapSphere(EntityTransform.position, viewDistance, targetLayer);

            foreach (var target in targets)
            {
                Vector3 dir = (target.transform.position - EntityTransform.position).normalized;
                dir.y = 0f;
                float angle = Vector3.Angle(EntityTransform.forward, dir);

                bool onSafeZone = false;

                if (target.TryGetComponent<PlayerStatus>(out var playerStatus))
                    onSafeZone = playerStatus.OnSafeZone;

                dist = Vector3.Distance(EntityTransform.position, target.transform.position);

                if (angle < viewAngle / 2)
                {
                    // 壁チェック
                    if (!Physics.Raycast(EntityTransform.position, dir, dist, obstacleLayer) &&
                        !onSafeZone)
                    {
                        PlayerInSight?.Invoke();
                        PlayerInSighting = true;
                        return true;
                    }
                }
                else if(dist < 3f)
                {
                    if (!Physics.Raycast(EntityTransform.position, dir, dist, obstacleLayer) &&
                        !onSafeZone)
                    {
                        PlayerInSight?.Invoke();
                        PlayerInSighting = true;
                        return true;
                    }
                }
            }

            if (PlayerInSighting)
            {
                PlayerOutOfSight?.Invoke();
                PlayerInSighting = false;
            }
            dist = 1000;
            return false;
        }

        public void ChasePlayer(Transform EntityTransform, NavMeshAgent agent)
        {
            if (player == null)
                return;

            Vector3 lookPos = player.position - EntityTransform.position;
            lookPos.y = 0;

            if (lookPos != Vector3.zero)
            {
                transform.rotation =
                    Quaternion.LookRotation(lookPos);
            }

            agent.SetDestination(player.position);
        }
    }
}
