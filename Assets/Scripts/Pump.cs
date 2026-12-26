using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class Pump : MonoBehaviour
{
    public float MoneyToBeAdded;
    public List<GameObject> pointstofollow;
    public int followpoint;
    public bool Follows;
    void Start()
    {
        followpoint = 0;
    }
    public void Update()
    {
        if (Follows)
        {
            transform.position = Vector3.MoveTowards(transform.position, pointstofollow[followpoint].transform.position, 10*Time.deltaTime);
            if (transform.position == pointstofollow[followpoint].transform.position)
            {
                if (pointstofollow.Count-1 > followpoint)
                {
                    followpoint++;
                    Follow();
                }
                else
                {
                    MainController.Instance.AddMoneyThisManyTimes(MoneyToBeAdded);
                    Destroy(gameObject);
                }
            }
        }
    }
    public void Follow()
    {
        Follows = true;
    }
}
