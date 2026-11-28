using _8likeGame.Scripts.Item;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using _8likeGame.Scripts.Managers;
using _8likeGame.Scripts.Player;

namespace _8likeGame.Scripts.UI
{
    public class StatusUI : MonoBehaviour
    {
        [SerializeField] private PlayerStatus _playerStatus;
        [SerializeField] private ItemInventory _itemInventory;
        [SerializeField] private TextMeshProUGUI _ofudaCountText;
        [SerializeField] private Image _uis;
        [SerializeField] private Image _strengthBarImage;

        void OnEnable()
        {
            _playerStatus.OnStrengthChanged += UpdateStrengthBar;
            _itemInventory.OnPickUpItem += UpdateOfudaCount;

            GameManager.Instance.OnPausing += UnActiveStatusUI;
            GameManager.Instance.OnExitPause += ActiveStatusUI;
        }

        void OnDisable()
        {
            _playerStatus.OnStrengthChanged -= UpdateStrengthBar;
            _itemInventory.OnPickUpItem -= UpdateOfudaCount;

            GameManager.Instance.OnPausing -= UnActiveStatusUI;
            GameManager.Instance.OnExitPause -= ActiveStatusUI;
        }
        private void UnActiveStatusUI() => _uis.gameObject.SetActive(false);
        private void ActiveStatusUI() => _uis.gameObject.SetActive(true);


        void Start()
        {
            _ofudaCountText.text =
            _itemInventory.GetItemCount(ItemInfo.ItemName.Ofuda).ToString() + "/5";
        }

        private void UpdateOfudaCount(ItemInfo.ItemName itemName)
        {
            _ofudaCountText.text =
            _itemInventory.GetItemCount(ItemInfo.ItemName.Ofuda).ToString() + "/5";
        }

        private void UpdateStrengthBar()
        {
            if (_playerStatus.GetStrength() < 1f)
            {
                _strengthBarImage.fillAmount = 0;
                return;
            }
            _strengthBarImage.fillAmount = _playerStatus.GetStrength() * 0.01f;
        }
    }
}
