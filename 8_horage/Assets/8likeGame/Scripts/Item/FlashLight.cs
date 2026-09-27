using Unity.VisualScripting;
using UnityEngine;

namespace _8likeGame.Scripts.Item
{
    public class FlashLight : MonoBehaviour, IItem,IInteractable
    {
        [SerializeField] private ItemInfo.ItemName itemName;
        private MeshRenderer meshRenderer;

        [SerializeField] private GameObject lightObj;

        public ItemInfo.ItemName GetItemName() => itemName;
        void Start()
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }

        public void PickUp()
        {
            GetComponent<MeshCollider>().enabled = false;
            Debug.Log(itemName + "が拾われました");
        }

        public void Use()
        {
            lightObj.SetActive(!lightObj.activeSelf);
            Debug.Log(itemName + "が使われました");
        }

        public void Select()
        {
            foreach (var material in meshRenderer.materials)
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
            foreach (var material in meshRenderer.materials)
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
