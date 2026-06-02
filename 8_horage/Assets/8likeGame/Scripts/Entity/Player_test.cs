// using System;
// using UnityEngine;

// public class Player_test : MonoBehaviour
// {
//     public static event Action<Transform> ReturnPlayerTransform;
//     public bool OnSafeZone { get; private set; } = true;
//     [SerializeField] private LayerMask SafeZoneLayer;

//     void Update()
//     {
//         Debug.Log(OnSafeZone);
//     }
//     void OnEnable()
//     {
//         PlayerDetector.PlayerInSight += OnReturnTransform;
//     }

//     void OnDisable()
//     {
//         PlayerDetector.PlayerInSight -= OnReturnTransform;
//     }

//     void OnTriggerEnter(Collider other)
//     {
//         if (((1 << other.gameObject.layer) & SafeZoneLayer) != 0)
//             OnSafeZone = true;
//     }

//     void OnTriggerExit(Collider other)
//     {
//         if (((1 << other.gameObject.layer) & SafeZoneLayer) != 0)
//             OnSafeZone = false;
//     }

//     private void OnReturnTransform() => ReturnPlayerTransform?.Invoke(transform);
// }
