using System;
using UnityEngine;

public class Fusuma : MonoBehaviour, IInteractObject, IInteractable
{
    [SerializeField] private Animator DoorAnimator;
    private int DoorState = 0;
    private bool isMovingDoor = false;
    private event Action DoorAnimationEnd;
    private MeshRenderer meshRenderer;

    //開閉アニメーションで発火
    public void OnDoorAnimationEnd() => DoorAnimationEnd?.Invoke();
    void OnEnable()
    {
        DoorAnimationEnd += OnMoving;
    }

    void OnDisable()
    {
        DoorAnimationEnd -= OnMoving;
    }

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void OnMoving() => isMovingDoor = false;

    public void OnActivate()
    {
        if (isMovingDoor) return;

        isMovingDoor = true;

        if (DoorState == 0)
        {
            DoorAnimator.SetTrigger("Open");
            DoorState++;
            return;
        }

        if (DoorState == 1)
        {
            DoorAnimator.SetTrigger("Close");
            DoorState = 0;
        }
    }

    public void Select()
    {
        meshRenderer.material.color =
        new Color(0.3f, 0.25f, 0f,0.8f);
    }

    public void UnSelect()
    {
        meshRenderer.material.color = Color.white;
    }
}
