using System;
using Unity.Mathematics;
using UnityEngine;
using _8likeGame.Scripts.Entity;

namespace _8likeGame.Scripts.Player
{
    public class PlayerStatus : MonoBehaviour
    {
        public int HP;
        public int MaxHP;

        [SerializeField] private float MaxStrength;
        [SerializeField] private float DrainStrength;
        [SerializeField] private float RecoverStrength;
        [SerializeField] private LayerMask SafeZoneLayer;
        [SerializeField] private float Strength;
        [SerializeField] private Animator PlayerDetectAnimation;
        public float GetStrength() => Strength;
        public bool IsExhausted => Strength <= 0;
        public bool OnSafeZone { get; private set; } = true;
        public static event Action<Transform> ReturnPlayerTransform;
        public event Action OnStrengthChenged;
        private void OnReturnTransform()
        {
            PlayerDetectAnimation.SetTrigger("Detect");
            ReturnPlayerTransform?.Invoke(transform);
        }

        void OnEnable()
        {
            PlayerDetector.PlayerInSight += OnReturnTransform;
        }

        void OnDisable()
        {
            PlayerDetector.PlayerInSight -= OnReturnTransform;
        }

        void Start()
        {
            Strength = MaxStrength;
        }

        void OnTriggerEnter(Collider other)
        {
            if (((1 << other.gameObject.layer) & SafeZoneLayer) != 0)
                OnSafeZone = true;
        }

        void OnTriggerExit(Collider other)
        {
            if (((1 << other.gameObject.layer) & SafeZoneLayer) != 0)
                OnSafeZone = false;
        }

        public void running()
        {
            Strength = math.clamp(Strength, 0, MaxStrength);
            Strength -= DrainStrength * Time.deltaTime;
            OnStrengthChenged?.Invoke();
        }

        public void Recover()
        {
            if (Strength < MaxStrength)
            {
                Strength = math.clamp(Strength, 0, MaxStrength);
                Strength += RecoverStrength * Time.deltaTime;
                OnStrengthChenged?.Invoke();
                return;
            }

            Strength = (int)Strength;
        }
    }
}
