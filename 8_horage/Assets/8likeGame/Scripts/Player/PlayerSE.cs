using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Player
{
    public class PlayerSE : MonoBehaviour
    {
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private PlayerStatus playerStatus;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private List<AudioClip> SEs;

        private bool isMoving;
        private bool isSprinting;
        private bool WalkSEPlaying = false;
        private bool SprintSEPlaying = false;

        void Update()
        {
            isMoving = playerInput.ismoving;
            isSprinting = playerInput.Sprint;

            if (isMoving && isSprinting && !playerStatus.IsExhausted)
            {
                SprintSEPlay();
                return;
            }

            if (isMoving)
            {
                WalkSEPlay();
                return;
            }

            if (!isMoving && !isSprinting && (WalkSEPlaying || SprintSEPlaying))
            {
                audioSource.Stop();
                SprintSEPlaying = false;
                WalkSEPlaying = false;
            }
        }

        private void SprintSEPlay()
        {
            if (SprintSEPlaying) return;

            audioSource.clip = SEs[1];
            audioSource.Play();
            SprintSEPlaying = true;
            WalkSEPlaying = false;
        }

        private void WalkSEPlay()
        {
            if (WalkSEPlaying) return;

            audioSource.clip = SEs[0];
            audioSource.Play();
            WalkSEPlaying = true;
            SprintSEPlaying = false;
        }
    }
}
