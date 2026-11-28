using UnityEngine;
using UnityEngine.AI;
using Cysharp.Threading.Tasks;
using _8likeGame.Scripts.Managers;

namespace _8likeGame.Scripts.Entity
{
    public class Kao : MonoBehaviour
    {
        private PlayerDetector _playerDetector;
        private NavMeshAgent _agent;
        private float _goingNextPointTime = 0f;

        [SerializeField] private float _speed;
        [SerializeField] private float _chaseSpeed;
        [SerializeField] private float _chaseTime;
        private SettingEntity _settingEntity;

        private bool _isPlayerInSight;
        public void PleaseSettingEntity(SettingEntity setting)
        {
            _settingEntity = setting;
        }

        private float _dist;

        private bool _isLosingPlayer;

        private enum State
        {
            Idle,
            Move,
            Chase,
            Stop,
        }

        private State _state;

        void OnEnable()
        {
            GameManager.Instance.OnReSpawn += ReStartMoving;
            GameManager.Instance.OnGameOver += PlayerEaten;
        }

        void OnDisable()
        {
            GameManager.Instance.OnReSpawn -= ReStartMoving;
            GameManager.Instance.OnGameOver -= PlayerEaten;
        }

        void Start()
        {
            _state = State.Idle;
            _agent = GetComponent<NavMeshAgent>();
            _playerDetector = GetComponent<PlayerDetector>();

            _agent.obstacleAvoidanceType =
                ObstacleAvoidanceType.NoObstacleAvoidance;

            _agent.speed = _speed;
        }

        void Update()
        {
            if (_state == State.Stop) return;

            //Debug.Log("dist:" + _dist);

            switch (_state)
            {
                case State.Idle:
                    _goingNextPointTime = 0f;
                    _isPlayerInSight = _playerDetector.IsPlayerInSight(transform, out _dist);
                    if (_isPlayerInSight)
                    {
                        StartChase();
                        return;
                    }

                    MoveRandomPoint();
                    break;

                case State.Move:
                    _isPlayerInSight = _playerDetector.IsPlayerInSight(transform, out _dist);
                    if (_isPlayerInSight)
                    {
                        StartChase();
                        return;
                    }

                    _goingNextPointTime += Time.deltaTime;

                    if ((!_agent.pathPending &&
                        _agent.remainingDistance <= _agent.stoppingDistance) ||
                        _goingNextPointTime >= 120f)
                    {
                        _state = State.Idle;
                    }
                    break;

                case State.Chase:
                    _isPlayerInSight = _playerDetector.IsPlayerInSight(transform, out _dist);
                    _playerDetector.ChasePlayer(transform, _agent);

                    if (_dist <= 1.5f)
                    {
                        GameManager.Instance.EndGame();
                    }

                    if (!_isPlayerInSight && !_isLosingPlayer)
                    {
                        LostPlayerAsync();
                    }
                    break;

                case State.Stop:
                    _agent.ResetPath();
                    break;
            }
        }

        private void MoveRandomPoint()
        {
            Transform nextMovePoint =
                _settingEntity.GetNextMovePoint();

            if (nextMovePoint == null)
                return;

            _agent.speed = _speed;
            _agent.SetDestination(nextMovePoint.position);

            _state = State.Move;
        }

        private void PlayerEaten()
        {
            _dist = 1000;
            _state = State.Stop;
        }

        private void StartChase()
        {
            _state = State.Chase;
            _agent.speed = _chaseSpeed;
        }

        private void ReStartMoving()
        {
            _state = State.Idle;
            _isPlayerInSight = false;
        }

        private async void LostPlayerAsync()
        {
            _isLosingPlayer = true;

            await UniTask.Delay(
                System.TimeSpan.FromSeconds(_chaseTime));

            // 途中でまた見つけたら追跡継続
            if (_playerDetector.IsPlayerInSight(transform, out _dist))
            {
                _isLosingPlayer = false;
                return;
            }

            _agent.speed = _speed;
            _state = State.Idle;

            _isLosingPlayer = false;
        }
    }
}
