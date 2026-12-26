using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameData : MonoBehaviour
{
    public List<SaveData> saveddata;
    public static GameData Instance;
    public List<GameObject> KeyInGame;
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
    }
    public void AddInAKey()
    {
        saveddata.Clear();
        for (int i = 0; i < KeyInGame.Count; i++)
        {
            SaveData SD = new SaveData();
            SD.Key = KeyInGame[i].GetComponent<key>().NumberOfThisKey;
            SD.KeyPostionX = KeyInGame[i].transform.position.x;
            SD.KeyPostionY = KeyInGame[i].transform.position.y;
            SD.KeyPostionZ = KeyInGame[i].transform.position.z;
            SD.Tag = KeyInGame[i].tag;
            saveddata.Add(SD);
        }
    }

    public void UpdatePosition()
    {
        for(int i=0;i<KeyInGame.Count;i++)
        {
            saveddata[i].KeyPostionX = KeyInGame[i].transform.position.x;
            saveddata[i].KeyPostionY = KeyInGame[i].transform.position.y;
            saveddata[i].KeyPostionZ = KeyInGame[i].transform.position.z;
            saveddata[i].Tag = KeyInGame[i].tag;
        }
        MainController.Instance.SaveKeylocations();
    }
}
