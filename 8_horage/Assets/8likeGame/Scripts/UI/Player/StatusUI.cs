using _8likeGame.Scripts.Item;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using _8likeGame.Scripts.Player;

public class StatusUI : MonoBehaviour
{
    [SerializeField] private PlayerStatus playerStatus;
    [SerializeField] private ItemInventory itemInventory;
    [SerializeField] private TextMeshProUGUI OfudaCountText;
    [SerializeField] private Image UIs;
    [SerializeField] private Image StrengthBarImage;

    void OnEnable()
    {
        playerStatus.OnStrengthChenged += UpdateStrengthBar;
        itemInventory.OnPickUpItem += UpdateOfudaCount;

        GameManager.Instance.OnPausing += UnActiveStatusUI;
        GameManager.Instance.ExitPause += ActiveStatusUI;
    }

    void OnDisable()
    {
        playerStatus.OnStrengthChenged -= UpdateStrengthBar;
        itemInventory.OnPickUpItem -= UpdateOfudaCount;

        GameManager.Instance.OnPausing -= UnActiveStatusUI;
        GameManager.Instance.ExitPause -= ActiveStatusUI;
    }
    private void UnActiveStatusUI() => UIs.gameObject.SetActive(false);
    private void ActiveStatusUI() => UIs.gameObject.SetActive(true);


    void Start()
    {
        OfudaCountText.text =
        itemInventory.GetItemCount(ItemInfo.ItemName.Ofuda).ToString() + "/5";
    }

    private void UpdateOfudaCount(ItemInfo.ItemName itemName)
    {
        OfudaCountText.text =
        itemInventory.GetItemCount(ItemInfo.ItemName.Ofuda).ToString() + "/5";
    }

    private void UpdateStrengthBar()
    {
        if (playerStatus.GetStrength() < 1f)
        {
            StrengthBarImage.fillAmount = 0;
            return;
        }
        StrengthBarImage.fillAmount = playerStatus.GetStrength() * 0.01f;
    }
}
