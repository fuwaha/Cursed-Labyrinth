using System;
using Unity.Mathematics;
using UnityEngine;
using _8likeGame.Scripts.Entity;

namespace _8likeGame.Scripts.Player
{
    public class PlayerStatus : MonoBehaviour
    {
        [SerializeField] private int _hp;
        [SerializeField] private int _maxHp;
        public int HP => _hp;
        public int MaxHP => _maxHp;

        [SerializeField] private float _maxStrength;
        [SerializeField] private float _drainStrength;
        [SerializeField] private float _recoverStrength;
        [SerializeField] private LayerMask _safeZoneLayer;
        [SerializeField] private float _strength;
        [SerializeField] private Animator _playerDetectAnimation;
        public float GetStrength() => _strength;
        public bool IsExhausted => _strength <= 0;
        public bool IsOnSafeZone { get; private set; } = true;
        public static event Action<Transform> OnReturnPlayerTransform;
        public event Action OnStrengthChanged;
        private void OnReturnTransform()
        {
            _playerDetectAnimation.SetTrigger("Detect");
            OnReturnPlayerTransform?.Invoke(transform);
        }

        void OnEnable()
        {
            PlayerDetector.OnPlayerInSight += OnReturnTransform;
        }

        void OnDisable()
        {
            PlayerDetector.OnPlayerInSight -= OnReturnTransform;
        }

        void Start()
        {
            _strength = _maxStrength;
        }

        void OnTriggerEnter(Collider other)
        {
            if (((1 << other.gameObject.layer) & _safeZoneLayer) != 0)
                IsOnSafeZone = true;
        }

        void OnTriggerExit(Collider other)
        {
            if (((1 << other.gameObject.layer) & _safeZoneLayer) != 0)
                IsOnSafeZone = false;
        }

        public void Running()
        {
            _strength = math.clamp(_strength, 0, _maxStrength);
            _strength -= _drainStrength * Time.deltaTime;
            OnStrengthChanged?.Invoke();
        }

        public void Recover()
        {
            if (_strength < _maxStrength)
            {
                _strength = math.clamp(_strength, 0, _maxStrength);
                _strength += _recoverStrength * Time.deltaTime;
                OnStrengthChanged?.Invoke();
                return;
            }

            _strength = (int)_strength;
        }
    }
}
