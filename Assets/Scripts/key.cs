using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class key : MonoBehaviour
{
    public int NumberOfThisKey;
    public GameObject InRays;
    RaycastHit hit;

    public void Start()
    {
        GameData.Instance.KeyInGame.Add(gameObject);
        GameData.Instance.AddInAKey();
    }
    public bool checking()
    {
        for (int i = 0; i < InRays.transform.childCount; i++)
        {
            Physics.Raycast(InRays.transform.GetChild(i).transform.position, Vector3.down * 5, out hit);
            if (hit.collider != null)
            {
                if (!hit.collider.CompareTag("plug"))
                {
                    return false;
                }
            }
        }
        return true;
    }
    public void ClickMovement()
    {
        transform.DOMoveY(0.55f, 0.1f).OnComplete(()=>
        {
            MainController.Instance.Flowmoney(gameObject,NumberOfThisKey.ToString());
            transform.DOMoveY(0.86f, 0.1f);  
        });
    }
    public void StopDG()
    {
        transform.DOPause();
        transform.position = new Vector3(transform.position.x, 0.86f, transform.position.z);
    }
}
