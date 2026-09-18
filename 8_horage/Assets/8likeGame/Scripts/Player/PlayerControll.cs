using _8likeGame.Scripts.Item;
using UnityEngine;

namespace _8likeGame.Scripts.Player
{
    public class PlayerControll : MonoBehaviour
    {
        [SerializeField] private Camera FPC;
        private Vector3 spawnPoint;
        private CameraControll _cameraController;
        private int scrollpos;
        private int MaxScrollPos;
        private int scrollPos
        {
            get => scrollpos;
            set => scrollpos = Mathf.Clamp(value, 0,  MaxScrollPos);
        }

        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _SprintMoveSpeed;

        private void Awake()
        {
            _cameraController = FPC.GetComponent<CameraControll>();
            spawnPoint = transform.position;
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
                FPC.transform.right * vectorXZ.x +
                FPC.transform.forward * vectorXZ.y;
            moveDirection.y = 0;
            moveDirection.Normalize();

            Vector3 move = moveDirection * magnitude * _moveSpeed * Time.deltaTime;;

            //移動処理
            if (isSprinting && isMoving && !playerStatus.IsExhausted)
            {
                playerStatus.running();
                move *= _SprintMoveSpeed;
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
            transform.position = spawnPoint;
            _cameraController.InitializeCameraRotation();
        }

        //インタラクト
        public void Interact(bool interact, int Scroll, GameObject HitObj, ItemInventory itemInventory)
        {
            MaxScrollPos = itemInventory.GetInventoryCount - 1;
            scrollPos += Scroll;

            if (!interact)
                return;

            if (HitObj != null)
            {
                if (HitObj.TryGetComponent<IInteractObject>(out var interactObject))
                {
                    interactObject.OnActivate();
                    return;
                }

                itemInventory.AddInventry(HitObj);
            }
            else
            {
                itemInventory.UseItem(scrollPos);
            }
        }
    }
}
