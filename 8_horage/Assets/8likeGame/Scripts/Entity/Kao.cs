using UnityEngine;
using UnityEngine.AI;
using Cysharp.Threading.Tasks;

namespace _8likeGame.Scripts.Entity
{
    public class Kao : MonoBehaviour
    {
        private PlayerDetector playerDetector;
        private NavMeshAgent agent;
        private float GoingNextPointTime = 0f;

        [SerializeField] private float speed;
        [SerializeField] private float chaseSpeed;
        [SerializeField] private float chaseTime;
        private SettingEntity settingEntity;

        private bool isPlayerInSight;
        public void PleaseSettingEntity(SettingEntity setting)
        {
            settingEntity = setting;
        }

        private float dist;

        private bool isLosingPlayer;

        private enum State
        {
            Idle,
            Move,
            Chase,
            Stop,
        }

        private State state;

        void OnEnable()
        {
            GameManager.Instance.ReSpawn += ReStartMoving;
            GameManager.Instance.GameOver += PlayerEated;
        }

        void OnDisable()
        {
            GameManager.Instance.ReSpawn -= ReStartMoving;
            GameManager.Instance.GameOver -= PlayerEated;
        }

        void Start()
        {
            state = State.Idle;
            agent = GetComponent<NavMeshAgent>();
            playerDetector = GetComponent<PlayerDetector>();

            agent.obstacleAvoidanceType =
                ObstacleAvoidanceType.NoObstacleAvoidance;

            agent.speed = speed;
        }

        void Update()
        {
            if (state == State.Stop) return;

            //Debug.Log("dist:" + dist);

            switch (state)
            {
                case State.Idle:
                    GoingNextPointTime = 0f;
                    isPlayerInSight = playerDetector.isPlayerInSight(transform, out dist);
                    if (isPlayerInSight)
                    {
                        StartChase();
                        return;
                    }

                    MoveRandomPoint();
                    break;

                case State.Move:
                    isPlayerInSight = playerDetector.isPlayerInSight(transform, out dist);
                    if (isPlayerInSight)
                    {
                        StartChase();
                        return;
                    }

                    GoingNextPointTime += Time.deltaTime;

                    if ((!agent.pathPending &&
                        agent.remainingDistance <= agent.stoppingDistance) ||
                        GoingNextPointTime >= 120f)
                    {
                        state = State.Idle;
                    }
                    break;

                case State.Chase:
                    isPlayerInSight = playerDetector.isPlayerInSight(transform, out dist);
                    playerDetector.ChasePlayer(transform, agent);

                    if (dist <= 1.5f)
                    {
                        GameManager.Instance.OnGameOver();
                    }

                    if (!isPlayerInSight && !isLosingPlayer)
                    {
                        LostPlayerAsync();
                    }
                    break;

                case State.Stop:
                    agent.ResetPath();
                    break;
            }
        }

        private void MoveRandomPoint()
        {
            Transform nextMovePoint =
                settingEntity.GetNextMovePoint();

            if (nextMovePoint == null)
                return;

            agent.speed = speed;
            agent.SetDestination(nextMovePoint.position);

            state = State.Move;
        }

        private void PlayerEated()
        {
            dist = 1000;
            state = State.Stop;
        }

        private void StartChase()
        {
            state = State.Chase;
            agent.speed = chaseSpeed;
        }

        private void ReStartMoving()
        {
            state = State.Idle;
            isPlayerInSight = false;
        }

        private async void LostPlayerAsync()
        {
            isLosingPlayer = true;

            await UniTask.Delay(
                System.TimeSpan.FromSeconds(chaseTime));

            // 途中でまた見つけたら追跡継続
            if (playerDetector.isPlayerInSight(transform, out dist))
            {
                isLosingPlayer = false;
                return;
            }

            agent.speed = speed;
            state = State.Idle;

            isLosingPlayer = false;
        }
    }
}