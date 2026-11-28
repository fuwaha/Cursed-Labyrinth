using System;
using UnityEngine;
using UnityEngine.AI;
using _8likeGame.Scripts.Player;

namespace _8likeGame.Scripts.Entity
{
    public class PlayerDetector : MonoBehaviour
    {
        [SerializeField] private float _viewDistance;
        [SerializeField] private float _viewAngle;
        [SerializeField] private LayerMask _targetLayer;
        [SerializeField] private LayerMask _obstacleLayer;
        private Transform _player;
        public static event Action OnPlayerInSight;
        public static event Action OnPlayerOutOfSight;
        private bool _isPlayerInSighting = false;

        void OnEnable()
        {
            PlayerStatus.OnReturnPlayerTransform += SetPlayerTransform;
        }

        void OnDisable()
        {
            PlayerStatus.OnReturnPlayerTransform -= SetPlayerTransform;
        }

        private void SetPlayerTransform(Transform playerTransform)
        {
            _player = playerTransform;
        }

        public bool IsPlayerInSight(Transform entityTransform, out float dist)
        {
            Collider[] targets = Physics.OverlapSphere(entityTransform.position, _viewDistance, _targetLayer);

            foreach (var target in targets)
            {
                Vector3 dir = (target.transform.position - entityTransform.position).normalized;
                dir.y = 0f;
                float angle = Vector3.Angle(entityTransform.forward, dir);

                bool isOnSafeZone = false;

                if (target.TryGetComponent<PlayerStatus>(out var playerStatus))
                    isOnSafeZone = playerStatus.IsOnSafeZone;

                dist = Vector3.Distance(entityTransform.position, target.transform.position);

                if (angle < _viewAngle / 2)
                {
                    // 壁チェック
                    if (!Physics.Raycast(entityTransform.position, dir, dist, _obstacleLayer) &&
                        !isOnSafeZone)
                    {
                        OnPlayerInSight?.Invoke();
                        _isPlayerInSighting = true;
                        return true;
                    }
                }
                else if(dist < 3f)
                {
                    if (!Physics.Raycast(entityTransform.position, dir, dist, _obstacleLayer) &&
                        !isOnSafeZone)
                    {
                        OnPlayerInSight?.Invoke();
                        _isPlayerInSighting = true;
                        return true;
                    }
                }
            }

            if (_isPlayerInSighting)
            {
                OnPlayerOutOfSight?.Invoke();
                _isPlayerInSighting = false;
            }
            dist = 1000;
            return false;
        }

        public void ChasePlayer(Transform entityTransform, NavMeshAgent agent)
        {
            if (_player == null)
                return;

            Vector3 lookPos = _player.position - entityTransform.position;
            lookPos.y = 0;

            if (lookPos != Vector3.zero)
            {
                transform.rotation =
                    Quaternion.LookRotation(lookPos);
            }

            agent.SetDestination(_player.position);
        }
    }
}
