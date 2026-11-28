using System;
using UnityEngine;
using _8likeGame.Scripts.Item;

namespace _8likeGame.Scripts.Stage
{
    public class Fusuma : MonoBehaviour, IInteractObject, IInteractable
    {
        [SerializeField] private Animator _doorAnimator;
        private int _doorState = 0;
        private bool _isMovingDoor = false;
        private event Action OnDoorAnimationEnded;
        private MeshRenderer _meshRenderer;

        //開閉アニメーションで発火
        public void OnDoorAnimationEnd() => OnDoorAnimationEnded?.Invoke();
        void OnEnable()
        {
            OnDoorAnimationEnded += OnMoving;
        }

        void OnDisable()
        {
            OnDoorAnimationEnded -= OnMoving;
        }

        void Start()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
        }

        private void OnMoving() => _isMovingDoor = false;

        public void OnActivate()
        {
            if (_isMovingDoor) return;

            _isMovingDoor = true;

            if (_doorState == 0)
            {
                _doorAnimator.SetTrigger("Open");
                _doorState++;
                return;
            }

            if (_doorState == 1)
            {
                _doorAnimator.SetTrigger("Close");
                _doorState = 0;
            }
        }

        public void Select()
        {
            _meshRenderer.material.color =
            new Color(0.3f, 0.25f, 0f,0.8f);
        }

        public void UnSelect()
        {
            _meshRenderer.material.color = Color.white;
        }
    }
}
