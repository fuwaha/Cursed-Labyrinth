using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Managers
{
    public class AudioManager : MonoBehaviour
    {
        private float volume = 0.5f; // デフォルトの音量を50に設定
        public float GetVolume() => volume;
        public void SetVolume(float newVolume) => volume = newVolume;

        public enum SE
        {
            Button,
            ButtonLong,
        }
        [SerializeField] private List<AudioClip> SEClips;

    }
}
