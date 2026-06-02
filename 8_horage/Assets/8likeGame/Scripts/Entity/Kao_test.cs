// using UnityEngine;
// using UnityEngine.AI;
// using Entity;
// using Cysharp.Threading.Tasks;
// using System.Collections.Generic;

// public class Kao_test : MonoBehaviour
// {
//     private PlayerDetector playerDetector;
//     private NavMeshAgent agent;

//     [SerializeField] private float speed;
//     [SerializeField] private float chaseSpeed;
//     [SerializeField] private float chaseTime;
//     [SerializeField] private List<Transform> MovePoints = new List<Transform>();
//     private bool isLosingPlayer;

//     private enum State
//     {
//         Idle,
//         Move,
//         Chase,
//     }

//     private State state = State.Idle;

//     void Start()
//     {
//         agent = GetComponent<NavMeshAgent>();
//         playerDetector = GetComponent<PlayerDetector>();

//         agent.obstacleAvoidanceType =
//             ObstacleAvoidanceType.NoObstacleAvoidance;

//         agent.speed = speed;
//     }

//     void Update()
//     {
//         // bool isPlayerInSight =
//         //     playerDetector.isPlayerInSight(transform);

//         switch (state)
//         {
//             case State.Idle:

//                 if (isPlayerInSight)
//                 {
//                     StartChase();
//                     return;
//                 }

//                 MoveRandomPoint();

//                 break;

//             case State.Move:

//                 if (isPlayerInSight)
//                 {
//                     StartChase();
//                     return;
//                 }

//                 if (!agent.pathPending &&
//                     agent.remainingDistance <= agent.stoppingDistance)
//                 {
//                     state = State.Idle;
//                 }

//                 break;

//             case State.Chase:

//                 playerDetector.ChasePlayer(transform,agent);

//                 if (!isPlayerInSight && !isLosingPlayer)
//                 {
//                     LostPlayerAsync().Forget();
//                 }

//                 break;
//         }
//     }

//     private void MoveRandomPoint()
//     {
//         Transform nextMovePoint =
//             MovePoints[Random.Range(0, MovePoints.Count)];

//         if (nextMovePoint == null)
//             return;

//         agent.speed = speed;
//         agent.SetDestination(nextMovePoint.position);

//         state = State.Move;
//     }

//     private void StartChase()
//     {
//         state = State.Chase;
//         agent.speed = chaseSpeed;
//     }

//     private async UniTask LostPlayerAsync()
//     {
//         isLosingPlayer = true;

//         await UniTask.Delay(
//             System.TimeSpan.FromSeconds(chaseTime));

//         // 途中でまた見つけたら追跡継続
//         if (playerDetector.isPlayerInSight(transform))
//         {
//             isLosingPlayer = false;
//             return;
//         }

//         agent.speed = speed;
//         state = State.Idle;

//         isLosingPlayer = false;
//     }
// }