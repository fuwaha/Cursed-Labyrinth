using UnityEngine;
using UnityEngine.Rendering;
using _8likeGame.Scripts.Managers;

namespace _8likeGame.Scripts.Player
{
    public class CameraControl : MonoBehaviour
    {
        private float _xRotation = 0f;
        private float _yRotation = 0f;
        [SerializeField]private float _yCameraSpeed = 100f;
        [SerializeField]private float _xCameraSpeed = 100f;
        private Vector2 _cameraSpeedMultiplier;

        void OnEnable()
        {
            GameManager.Instance.UIManager.OnUpdateScrollSensitivity +=
                UpdateCameraSpeedMultiplier;
        }

        void OnDisable()
        {
            GameManager.Instance.UIManager.OnUpdateScrollSensitivity -=
                UpdateCameraSpeedMultiplier;
        }

        void Start()
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            _cameraSpeedMultiplier =
                GameManager.Instance.UIManager.GetScrollSensitivity();
        }

        private void UpdateCameraSpeedMultiplier() =>
            _cameraSpeedMultiplier = GameManager.Instance.UIManager.GetScrollSensitivity();

        /// <summary>
        ///     指定の回転速度でカメラを回転させる
        ///     マウスの移動量をそのまま使用する場合はuseDeltaTimeにfalseを指定
        /// </summary>
        /// <param name="rotation"></param>
        /// <param name="useDeltaTime"></param>
        ///
        public void RotateCamera(Vector2 rotation, bool useDeltaTime)
        {
            rotation = new Vector2(rotation.x * _xCameraSpeed * _cameraSpeedMultiplier.x, rotation.y * _yCameraSpeed * _cameraSpeedMultiplier.y);

            if (useDeltaTime)
                rotation *= 5f * Time.deltaTime * 100f;
            _xRotation += rotation.x;
            _yRotation -= rotation.y;

            //Y軸回転角度制限
            _yRotation = Mathf.Clamp(_yRotation, -80f, 80f);

            transform.rotation = Quaternion.Euler(_yRotation, _xRotation, 0f);

            //Debug.Log(transform.rotation);
        }

        public void InitializeCameraRotation()
        {
            _xRotation = 0;
            _yRotation = 0;
        }

    }
}
