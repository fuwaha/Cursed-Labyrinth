using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Managers
{
    public class AudioManager : MonoBehaviour
    {
        public float volume { get; private set; } = 0.5f; // デフォルトの音量を50に設定
        public void SetVolume(float newVolume) => volume = newVolume;
        private AudioSource audioSource;

        void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }

        public enum SE
        {
            Button,
            ButtonLong,
        }
        [SerializeField] private List<AudioClip> SEClips;

        public void SEPlay(SE se) { audioSource.PlayOneShot(SEClips[(int)se]); }

    }
}
