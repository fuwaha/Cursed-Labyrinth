using _8likeGame.Scripts.Item;
using Unity.Mathematics;
using UnityEngine;
namespace _8likeGame.Scripts.Player
{
    public class PlayerLogic : MonoBehaviour
    {
        private PlayerControll _player;
        private PlayerInput _playerInput;
        private PlayerStatus _playerStatus;
        private CameraRayCast _cameraRayCast;
        private ItemInventory _itemInventory;

        private void Awake()
        {
            _player = GetComponent<PlayerControll>();
            _playerInput = GetComponent<PlayerInput>();
            _playerStatus = GetComponent<PlayerStatus>();
            _cameraRayCast = GetComponent<CameraRayCast>();
            _itemInventory = GetComponent<ItemInventory>();
        }

        void OnEnable()
        {
            _itemInventory.OnPickUpItem += CheckClear;
            GameManager.Instance.ReSpawn += ReSpawnPlayer;
        }

        void OnDisable()
        {
            _itemInventory.OnPickUpItem -= CheckClear;
            GameManager.Instance.ReSpawn -= ReSpawnPlayer;
        }

        private void Update()
        {
            _player.Interact
            (_playerInput.Interact,
            _playerInput.Scroll,
            _cameraRayCast.HitObj,
            _itemInventory);

            GameManager.Instance.SwitchPausingFromKey
            (_playerInput.Pause);

            _player.RotateCamera(_playerInput.LookRotation, !_playerInput.IsUsingMouse);
        }

        private void FixedUpdate()
        {
            _player.Move(_playerInput.MoveDirection, _playerInput.Sprint, _playerInput.ismoving, _playerStatus);
        }

        private void CheckClear(ItemInfo.ItemName itemName)
        {
            if (itemName != ItemInfo.ItemName.Ofuda) return;

            if (_itemInventory.GetItemCount(ItemInfo.ItemName.Ofuda) == 5)
                GameManager.Instance.OnGameClear();
        }

        private void ReSpawnPlayer()
        {
            _playerInput.PlayInputMode();
            _player.ReSpawn();
        }
    }
}
