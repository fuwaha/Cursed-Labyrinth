using UnityEngine;
using UnityEngine.Rendering;

namespace _8likeGame.Scripts.Player
{
    public class CameraControll : MonoBehaviour
    {
        private float _xRotation = 0f;
        private float _yRotation = 0f;
        [SerializeField]private float YcameraSpeed = 100f;
        [SerializeField]private float XcameraSpeed = 100f;
        private Vector2 cameraSpeedMultiplier;

        void OnEnable()
        {
            GameManager.Instance._uiManager.UpdateScrollSensitivity +=
                UpdatecameraSpeedMultiplier;
        }

        void OnDisable()
        {
            GameManager.Instance._uiManager.UpdateScrollSensitivity -=
                UpdatecameraSpeedMultiplier;
        }

        void Start()
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            cameraSpeedMultiplier =
                GameManager.Instance._uiManager.GetScrollSensitivity();
        }

        private void UpdatecameraSpeedMultiplier() =>
            cameraSpeedMultiplier = GameManager.Instance._uiManager.GetScrollSensitivity();

        /// <summary>
        ///     指定の回転速度でカメラを回転させる
        ///     マウスの移動量をそのまま使用する場合はuseDeltaTimeにfalseを指定
        /// </summary>
        /// <param name="rotation"></param>
        /// <param name="useDeltaTime"></param>
        /// 
        public void RotateCamera(Vector2 rotation, bool useDeltaTime)
        {
            rotation = new Vector2(rotation.x * XcameraSpeed * cameraSpeedMultiplier.x, rotation.y * YcameraSpeed * cameraSpeedMultiplier.y);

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
