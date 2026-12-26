using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Emptyracks : MonoBehaviour
{
    public GameObject KeyPresentHolding;
    RaycastHit Hit;
    public void Update()
    {
        Physics.Raycast(transform.position, Vector3.up * 5, out Hit);
        Debug.DrawRay(transform.position, Vector3.up * 5, Color.yellow);
    }
    public void Clear()
    {
        KeyPresentHolding = null;
        transform.tag = "Emptyrack";
    }
    public void CheckWhatIHave()
    {
        Physics.Raycast(transform.position, Vector3.up * 5, out Hit);
        if (Hit.collider != null)
        {
            if (Hit.collider.tag == "key")
            {
                KeyPresentHolding = Hit.collider.gameObject;
                tag = "Fullrack";
            }
        }
        else
        {
            KeyPresentHolding = null;
            tag = "Emptyrack";
        }
    }
}
