using System;
using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Stage
{
    public class Road : MonoBehaviour
    {
        [SerializeField] private GameObject _upPoint;
        [SerializeField] private GameObject _downPoint;
        [SerializeField] private GameObject _rightPoint;
        [SerializeField] private GameObject _leftPoint;
        public GameObject UpPoint => _upPoint;
        public GameObject DownPoint => _downPoint;
        public GameObject RightPoint => _rightPoint;
        public GameObject LeftPoint => _leftPoint;
        [SerializeField] private GameObject _upWalls;
        [SerializeField] private GameObject _downWalls;
        [SerializeField] private GameObject _rightWalls;
        [SerializeField] private GameObject _leftWalls;
        [SerializeField] private Transform _setEntityPos;
        public Transform EntityPos => _setEntityPos;

        [SerializeField] private List<Transform> _setOfudaPoints = new List<Transform>();
        public List<Transform> SetOfudaPoints => _setOfudaPoints;

        public void CreateWall(GameObject prefab, String direction)
        {
            if ("Up" == direction)
            {
                _upWalls.transform.GetChild(0).gameObject.SetActive(true);
                _upWalls.transform.GetChild(1).gameObject.SetActive(false);

                var points = _upWalls.transform.GetChild(2);

                for (int i = 0; i < points.childCount; i++)
                {
                    _setOfudaPoints.Add(points.GetChild(i));
                }
            }
            else if ("Down" == direction)
            {
                _downWalls.transform.GetChild(0).gameObject.SetActive(true);
                _downWalls.transform.GetChild(1).gameObject.SetActive(false);

                var points = _downWalls.transform.GetChild(2);

                for (int i = 0; i < points.childCount; i++)
                {
                    _setOfudaPoints.Add(points.GetChild(i));
                }
            }
            else if ("Right" == direction)
            {
                _rightWalls.transform.GetChild(0).gameObject.SetActive(true);
                _rightWalls.transform.GetChild(1).gameObject.SetActive(false);

                var points = _rightWalls.transform.GetChild(2);

                for (int i = 0; i < points.childCount; i++)
                {
                    _setOfudaPoints.Add(points.GetChild(i));
                }
            }
            else if ("Left" == direction)
            {
                _leftWalls.transform.GetChild(0).gameObject.SetActive(true);
                _leftWalls.transform.GetChild(1).gameObject.SetActive(false);

                var points = _leftWalls.transform.GetChild(2);

                for (int i = 0; i < points.childCount; i++)
                {
                    _setOfudaPoints.Add(points.GetChild(i));
                }
            }
        }

        public void SetOfuda(GameObject ofuda)
        {
            int index = UnityEngine.Random.Range(0, _setOfudaPoints.Count - 1);
            Transform point = _setOfudaPoints[index].transform;

            Instantiate(ofuda, point);
        }

    }
}
