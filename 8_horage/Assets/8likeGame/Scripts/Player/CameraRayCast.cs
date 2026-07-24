using UnityEngine;

namespace _8likeGame.Scripts.Player
{
    public class CameraRayCast : MonoBehaviour
    {
        [SerializeField] private LayerMask ItemLayer;
        [SerializeField] private LayerMask InteractObjectLayer;
        [SerializeField] private float RayDistance;
        private Ray ray;
        public RaycastHit hit;
        public bool isRayHit { get; private set; }
        public GameObject HitObj { get; private set; }
        private IInteractable iinteractable;

        void Update()
        {
            ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            isRayHit = Physics.Raycast(ray, out hit, RayDistance, ItemLayer) ?
            Physics.Raycast(ray, out hit, RayDistance, ItemLayer) : Physics.Raycast(ray, out hit, RayDistance, InteractObjectLayer);

            HitObj = isRayHit ? hit.collider.gameObject : null;

            if (HitObj != null && HitObj.TryGetComponent<IInteractable>(out iinteractable))
                iinteractable.Select();

            if (!isRayHit && iinteractable != null)
            {
                iinteractable.UnSelect();
                iinteractable = null;
            }
        }
    }
}
