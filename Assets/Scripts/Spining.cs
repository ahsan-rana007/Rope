using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Spining : MonoBehaviour
{
    public float x, y, z;
    void Update()
    {
        transform.Rotate(x, y,-z*Time.deltaTime);
    }
}
