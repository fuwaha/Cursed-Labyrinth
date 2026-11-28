using UnityEngine;

namespace _8likeGame.Scripts.Stage
{
    public class StartPoint : MonoBehaviour
    {
        [SerializeField] private Transform _connectPoint;
        public Transform ConnectPoint => _connectPoint;
    }
}
