using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Player
{
    public class PlayerSE : MonoBehaviour
    {
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private PlayerStatus _playerStatus;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private List<AudioClip> _ses;

        private bool _isMoving;
        private bool _isSprinting;
        private bool _isWalkSePlaying = false;
        private bool _isSprintSePlaying = false;

        void Update()
        {
            _isMoving = _playerInput.IsMoving;
            _isSprinting = _playerInput.IsSprint;

            if (_isMoving && _isSprinting && !_playerStatus.IsExhausted)
            {
                SprintSEPlay();
                return;
            }

            if (_isMoving)
            {
                WalkSEPlay();
                return;
            }

            if (!_isMoving && !_isSprinting && (_isWalkSePlaying || _isSprintSePlaying))
            {
                _audioSource.Stop();
                _isSprintSePlaying = false;
                _isWalkSePlaying = false;
            }
        }

        private void SprintSEPlay()
        {
            if (_isSprintSePlaying) return;

            _audioSource.clip = _ses[1];
            _audioSource.Play();
            _isSprintSePlaying = true;
            _isWalkSePlaying = false;
        }

        private void WalkSEPlay()
        {
            if (_isWalkSePlaying) return;

            _audioSource.clip = _ses[0];
            _audioSource.Play();
            _isWalkSePlaying = true;
            _isSprintSePlaying = false;
        }
    }
}
