using _8likeGame.Scripts.Item;
using _8likeGame.Scripts.Stage;
using UnityEngine;

namespace _8likeGame.Scripts.Player
{
    public class PlayerControl : MonoBehaviour
    {
        [SerializeField] private Camera _fpc;
        private Vector3 _spawnPoint;
        private CameraControl _cameraController;
        private int _scrollPos;
        private int _maxScrollPos;
        private int ScrollPos
        {
            get => _scrollPos;
            set => _scrollPos = Mathf.Clamp(value, 0,  _maxScrollPos);
        }

        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _sprintMoveSpeed;

        private void Awake()
        {
            _cameraController = _fpc.GetComponent<CameraControl>();
            _spawnPoint = transform.position;
        }

        /// <summary>
        ///     入力に基づく移動処理
        /// </summary>
        /// <param name="vectorXZ"></param>
        ///
        public void Move(Vector2 vectorXZ, bool isSprinting, bool isMoving, PlayerStatus playerStatus)
        {
            var magnitude = vectorXZ.magnitude;

            // カメラ方向の移動ベクトル計算
            var moveDirection =
                _fpc.transform.right * vectorXZ.x +
                _fpc.transform.forward * vectorXZ.y;
            moveDirection.y = 0;
            moveDirection.Normalize();

            Vector3 move = moveDirection * magnitude * _moveSpeed * Time.deltaTime;;

            //移動処理
            if (isSprinting && isMoving && !playerStatus.IsExhausted)
            {
                playerStatus.Running();
                move *= _sprintMoveSpeed;
            }
            else if (!isSprinting || !isMoving)
            {
                playerStatus.Recover();
            }

            transform.Translate(move);
        }

        public void RotateCamera(Vector2 rotation, bool useDeltaTime)
        {
            _cameraController.RotateCamera(rotation, useDeltaTime);
        }

        public void ReSpawn()
        {
            transform.position = _spawnPoint;
            _cameraController.InitializeCameraRotation();
        }

        //インタラクト
        public void Interact(bool isInteractPressed, int scroll, GameObject hitObj, ItemInventory itemInventory)
        {
            _maxScrollPos = itemInventory.GetInventoryCount - 1;
            ScrollPos += scroll;

            if (!isInteractPressed)
                return;

            if (hitObj != null)
            {
                if (hitObj.TryGetComponent<IInteractObject>(out var interactObject))
                {
                    interactObject.OnActivate();
                    return;
                }

                itemInventory.AddInventory(hitObj);
            }
            else
            {
                itemInventory.UseItem(ScrollPos);
            }
        }
    }
}
