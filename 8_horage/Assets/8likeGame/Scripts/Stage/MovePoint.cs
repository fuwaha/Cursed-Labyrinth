using _8likeGame.Scripts.Entity;
using NUnit.Framework;
using UnityEngine;

public class MovePoint : MonoBehaviour
{
    [SerializeField] private LayerMask EntityLayer;
    // private void OnTriggerEnter(Collider other)
    // {
    //     if (((1 << other.gameObject.layer) & EntityLayer) != 0)
    //     {
    //         MovePointPool movePointPool = other.GetComponent<Kao>().movePointPool;

    //         if (movePointPool != null)
    //         {
    //             movePointPool.AddMovePoint(this);

    //         }
    //     }
    // }

    // private void OnTriggerExit(Collider other)
    // {
    //     if (((1 << other.gameObject.layer) & EntityLayer) != 0)
    //     {
    //         MovePointPool movePointPool = other.GetComponent<Kao>().movePointPool;

    //         if (movePointPool != null)
    //         {
    //             movePointPool.RemoveMovePoint(this);
    //         }
    //     }
    // }
}