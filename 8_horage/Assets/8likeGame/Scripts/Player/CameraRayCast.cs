using UnityEngine;
using _8likeGame.Scripts.Item;

namespace _8likeGame.Scripts.Player
{
    public class CameraRayCast : MonoBehaviour
    {
        [SerializeField] private LayerMask _itemLayer;
        [SerializeField] private LayerMask _interactObjectLayer;
        [SerializeField] private float _rayDistance;
        private Ray _ray;
        private RaycastHit _hit;
        public RaycastHit Hit => _hit;
        public bool IsRayHit { get; private set; }
        public GameObject HitObj { get; private set; }
        private IInteractable _interactable;

        void Update()
        {
            _ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            IsRayHit = Physics.Raycast(_ray, out _hit, _rayDistance, _itemLayer) ?
            Physics.Raycast(_ray, out _hit, _rayDistance, _itemLayer) : Physics.Raycast(_ray, out _hit, _rayDistance, _interactObjectLayer);

            HitObj = IsRayHit ? _hit.collider.gameObject : null;

            if (HitObj != null && HitObj.TryGetComponent<IInteractable>(out _interactable))
                _interactable.Select();

            if (!IsRayHit && _interactable != null)
            {
                _interactable.UnSelect();
                _interactable = null;
            }
        }
    }
}
