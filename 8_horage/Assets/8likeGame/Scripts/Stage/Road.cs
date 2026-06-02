using System;
using System.Collections.Generic;
using UnityEngine;

public class Road : MonoBehaviour
{
    public GameObject UpPoint;
    public GameObject DownPoint;
    public GameObject RightPoint;
    public GameObject LeftPoint;
    [SerializeField] private GameObject UpWalls;
    [SerializeField] private GameObject DownWalls;
    [SerializeField] private GameObject RightWalls;
    [SerializeField] private GameObject LeftWalls;
    [SerializeField] private Transform SetEntityPos;
    public Transform EntityPos => SetEntityPos;
    
    public List<Transform> SetOfudaPoints = new List<Transform>();

    public void CreateWall(GameObject prefab, String direction)
    {
        if ("Up" == direction)
        {
            UpWalls.transform.GetChild(0).gameObject.SetActive(true);
            UpWalls.transform.GetChild(1).gameObject.SetActive(false);

            var points = UpWalls.transform.GetChild(2);

            for (int i = 0; i < points.childCount; i++)
            {
                SetOfudaPoints.Add(points.GetChild(i));
            }
        }
        else if ("Down" == direction)
        {
            DownWalls.transform.GetChild(0).gameObject.SetActive(true);
            DownWalls.transform.GetChild(1).gameObject.SetActive(false);

            var points = DownWalls.transform.GetChild(2);

            for (int i = 0; i < points.childCount; i++)
            {
                SetOfudaPoints.Add(points.GetChild(i));
            }
        }
        else if ("Right" == direction)
        {
            RightWalls.transform.GetChild(0).gameObject.SetActive(true);
            RightWalls.transform.GetChild(1).gameObject.SetActive(false);

            var points = RightWalls.transform.GetChild(2);

            for (int i = 0; i < points.childCount; i++)
            {
                SetOfudaPoints.Add(points.GetChild(i));
            }
        }
        else if ("Left" == direction)
        {
            LeftWalls.transform.GetChild(0).gameObject.SetActive(true);
            LeftWalls.transform.GetChild(1).gameObject.SetActive(false);

            var points = LeftWalls.transform.GetChild(2);

            for (int i = 0; i < points.childCount; i++)
            {
                SetOfudaPoints.Add(points.GetChild(i));
            }
        }
    }

    public void SetOfuda(GameObject ofuda)
    {
        int index = UnityEngine.Random.Range(0, SetOfudaPoints.Count - 1);
        Transform point = SetOfudaPoints[index].transform;

        Instantiate(ofuda, point);
    }

}

