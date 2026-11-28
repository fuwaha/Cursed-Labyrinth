using Unity.VisualScripting;
using UnityEngine;

namespace _8likeGame.Scripts.Item
{
    public class Ofuda : MonoBehaviour, IItem,IInteractable
    {
        [SerializeField] private ItemInfo.ItemName _itemName;
        private MeshRenderer _meshRenderer;

        public ItemInfo.ItemName GetItemName() => _itemName;
        void Start()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
        }

        public void PickUp()
        {
            gameObject.SetActive(false);
            Debug.Log(_itemName + "が拾われました");
        }

        public void Use()
        {
            Debug.Log(_itemName + "が使われました");
        }

        public void Select()
        {
            foreach (var material in _meshRenderer.materials)
            {
                material.SetColor
                (
                    "_EmissionColor",
                    new Color(0.3f, 0.25f, 0f)
                );
            }
        }

        public void UnSelect()
        {
            foreach (var material in _meshRenderer.materials)
            {
                material.SetColor
                (
                    "_EmissionColor",
                    Color.black
                );
            }
        }
    }
}
