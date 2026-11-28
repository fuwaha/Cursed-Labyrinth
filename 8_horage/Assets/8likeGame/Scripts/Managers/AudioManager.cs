using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Managers
{
    public class AudioManager : MonoBehaviour
    {
        public float Volume { get; private set; } = 0.5f; // デフォルトの音量を50に設定
        public void SetVolume(float newVolume) => Volume = newVolume;
        private AudioSource _audioSource;

        void Start()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        public enum SE
        {
            Button,
            ButtonLong,
        }
        [SerializeField] private List<AudioClip> _seClips;

        public void SEPlay(SE se) { _audioSource.PlayOneShot(_seClips[(int)se]); }

    }
}
